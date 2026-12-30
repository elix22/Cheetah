#!/usr/bin/env python3
"""Writes bindings/csharp/Cheetah.cs, the C# of platform/include/purr/embed.h, as clang reads that header.

  python3 bindings/generate.py [--check]     needs clang ($CC)

--check writes nothing and fails if the file isn't what the header gives. bindings/check.py compares it with C.

The names are C's. `bool` in a struct is a byte and text is a byte*, so every struct is C's own bytes and nothing is
copied on the way; who owns a pointer, and until when, is in the header."""
import json, os, re, subprocess, sys

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), '..'))
HEADER = os.path.join(ROOT, 'platform', 'include', 'purr', 'embed.h')
OUT = os.path.join(ROOT, 'bindings', 'csharp', 'Cheetah.cs')
INCLUDE = ['-I' + os.path.join(ROOT, 'platform', 'include'), '-I' + os.path.join(ROOT, 'engine', 'include')]
OWN = {'purr_embed_made_by'}  # The library calls it itself as it's loaded, and Windows' doesn't export it (tools/embed_api.mjs)
OPAQUE = {'purr_embed', 'purr_host_game'}  # Only ever pointed at
PLAIN = {'uint8_t': 'byte', 'int8_t': 'sbyte', 'uint16_t': 'ushort', 'int16_t': 'short', 'uint32_t': 'uint', 'int32_t': 'int',
         'uint64_t': 'ulong', 'int64_t': 'long', 'size_t': 'nuint', 'int': 'int', 'unsigned int': 'uint', 'float': 'float',
         'double': 'double', 'char': 'byte', 'void': 'void', 'bool': 'byte', '_Bool': 'byte'}
KEYWORDS = {'in', 'out', 'ref', 'event', 'base', 'object', 'string', 'params', 'lock', 'checked', 'fixed', 'operator', 'is', 'as'}


def read():
    """The header's functions, structs, enums and numbers"""
    text = open(HEADER, encoding='utf-8').read()
    ast = json.loads(subprocess.run([os.environ.get('CC', 'clang'), '-std=c17', '-fsyntax-only', *INCLUDE,
                                     '-Xclang', '-ast-dump=json', HEADER], check=True, capture_output=True).stdout)
    functions, records, enums, constants, by_id = [], {}, {}, [], {}
    said = set(re.findall(r'\w+', text))
    for node in ast['inner']:
        kind, name = node['kind'], node.get('name')
        if kind == 'FunctionDecl' and name.startswith('purr_embed_') and name not in OWN:
            functions.append(node)
        elif kind in ('RecordDecl', 'EnumDecl'):
            by_id[node['id']] = node
            if name and node.get('inner'):
                (records if kind == 'RecordDecl' else enums)[name] = node
            elif kind == 'EnumDecl' and node['inner'][0]['name'] in said:
                constants.append(node)
        elif kind == 'TypedefDecl' and name not in records and name not in enums:  # typedef struct { ... } name
            owned = node['inner'][0]
            own = by_id.get((owned.get('ownedTagDecl') or owned.get('decl') or {}).get('id'))
            if own and own.get('inner') and not own.get('name'):
                (records if own['kind'] == 'RecordDecl' else enums)[name] = own
                if own in constants:
                    constants.remove(own)
    numbers = re.findall(r'^#define (PURR_EMBED_\w+) (\d+)u?\s*(?://.*)?$', text, re.M)
    if not functions or not numbers:
        sys.exit('nothing was found in ' + HEADER)
    enums = {n: e for n, e in enums.items() if n in said}  # Also those a comment says a number is one of
    return functions, records, enums, constants, numbers


def main():
    functions, records, enums, constants, numbers = read()
    wanted = []  # Structs by the order they are met in

    def type_of(c):
        """C# for a C type, and how many of them where it is an array"""
        c = re.sub(r'\b(const|struct|enum)\b', '', c).strip()
        many = re.fullmatch(r'(.*?)\s*\[(\d+)\]', c)
        if many:
            return type_of(many[1])[0], int(many[2])
        stars = c.count('*')
        name = c.replace('*', '').strip()
        if name in PLAIN:
            return PLAIN[name] + '*' * stars, 0
        if name in OPAQUE and not stars:
            sys.exit(f'{name} is taken by value, and only known as a pointer')
        if name in enums:
            return name + '*' * stars, 0
        if name in records or name in OPAQUE:
            if name not in wanted:
                wanted.append(name)
            return name + '*' * stars, 0
        sys.exit(f'embed.h uses `{c}`, which this script has no C# for')

    safe = lambda name: '@' + name if name in KEYWORDS else name

    calls = []
    for f in functions:
        args = []
        for a in (n for n in f.get('inner', []) if n['kind'] == 'ParmVarDecl'):
            c = a['type']['qualType']
            t, many = type_of(c)
            plain_bool = c in ('bool', '_Bool')
            args.append(('[M(U.I1)] bool ' if plain_bool else t + ('* ' if many else ' ')) + safe(a['name']))
        result = f['type']['qualType'].split('(')[0].strip()
        gives = 'bool' if result in ('bool', '_Bool') else type_of(result)[0]
        calls.append('    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]'
                     + (' [return: M(U.I1)]' if gives == 'bool' else '')
                     + f"\n    public static extern {gives} {f['name']}({', '.join(args)});")

    def values(node):
        at = -1
        for one in node['inner']:
            if one['kind'] != 'EnumConstantDecl':
                continue
            given = next((i['value'] for i in one.get('inner', []) if 'value' in i), None)
            at = int(given) if given is not None else at + 1
            yield one['name'], at

    structs = []
    for name in wanted:  # Grows while it runs, by the structs in these
        if name in OPAQUE:
            structs.append(f'public struct {name} {{ }}')
            continue
        fields, arrays = [], []
        for f in (n for n in records[name]['inner'] if n['kind'] == 'FieldDecl'):
            if 'name' not in f or f.get('isBitfield'):
                sys.exit(f'{name} has a field without a name or of some bits, which this script has no C# for')
            t, many = type_of(f['type']['qualType'])
            if not many:
                fields.append(f"    public {t} {safe(f['name'])};")
            elif t in PLAIN.values():
                fields.append(f"    public fixed {t} {safe(f['name'])}[{many}];")
            else:
                fields.append(f"    public {f['name']}_array {safe(f['name'])};")
                arrays.append(f"    [InlineArray({many})] public struct {f['name']}_array {{ {t} first; }}")
        structs.append('[StructLayout(LayoutKind.Sequential)]\npublic unsafe struct ' + name + '\n{\n' + '\n'.join(fields + arrays) + '\n}')

    listed = []
    for name, node in enums.items():
        rows = list(values(node))
        listed.append(f"public enum {name}{' : uint' if min(v for _, v in rows) >= 0 else ''}\n{{\n"
                      + '\n'.join(f'    {n} = {v},' for n, v in rows) + '\n}')
    consts = [f'    public const uint {n} = {v};' for n, v in numbers] + [f'    public const uint {n} = {v};' for c in constants for n, v in values(c)]

    text = '\n'.join(['''// Written by bindings/generate.py from platform/include/purr/embed.h, which says what everything here does. Don't edit.
#nullable disable
#pragma warning disable CS0649, CS0169, CS8981
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using M = System.Runtime.InteropServices.MarshalAsAttribute;
using U = System.Runtime.InteropServices.UnmanagedType;

namespace Purr;

public static unsafe partial class Cheetah
{
    // On Android and iOS the game's library has Cheetah in it. A page's is a program of its own, which C# can't call so.
#if __IOS__
    public const string Library = "@rpath/purr_game.framework/purr_game";
#elif __ANDROID__
    public const string Library = "purr_game";
#else
    public const string Library = "purr_embed";
#endif
''', *consts, '', '\n\n'.join(calls), '}', '', '\n\n'.join(structs), '', '\n\n'.join(listed), ''])

    if '--check' in sys.argv:
        old = open(OUT, encoding='utf-8').read() if os.path.exists(OUT) else ''
        if old != text:
            sys.exit('bindings/csharp/Cheetah.cs is not what embed.h gives: run python3 bindings/generate.py and commit it')
    else:
        with open(OUT, 'w', encoding='utf-8', newline='\n') as out:
            out.write(text)
    print(f'{len(calls)} functions, {len(structs)} structs, {len(listed)} enums')


main()
