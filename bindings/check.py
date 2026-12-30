#!/usr/bin/env python3
"""Checks bindings/csharp/Cheetah.cs against C, and runs a match through it.

  python3 bindings/check.py [--match <folder>]     needs clang ($CC) and the .NET 10 SDK

Every struct's size and every field's place must be C's. With --match, a folder `purr unity
compiler/cli/tests/unity_ios_game -o <folder> --release` made, every function must be in the library, and the match
unity_ios_host.c runs in C must end in the same worlds when C# runs it, on every system."""
import argparse, glob, os, re, shutil, subprocess, sys, tempfile

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), '..'))
BINDINGS = os.path.join(ROOT, 'bindings', 'csharp', 'Cheetah.cs')
WORLDS = {60: '2fb37ab3be0b05f3', 120: '5765693ebceed731', 180: '4db11794bbe092b4', 240: 'ebbd87e058db9e11'}  # As unity_ios_test.mjs prints them
ap = argparse.ArgumentParser()
ap.add_argument('--match')
a = ap.parse_args()

text = open(BINDINGS, encoding='utf-8').read()
structs = {n: re.findall(r'^    public (fixed )?[\w*]+ @?(\w+)(?:\[\d+\])?;', body, re.M)
           for n, body in re.findall(r'^public unsafe struct (\w+)\n\{\n(.*?)^\}', text, re.M | re.S)}
functions = [f for f in re.findall(r'public static extern [\w*]+ (\w+)\(', text) if f != 'purr_embed_console']  # A development build's alone
word = lambda f: '@' + f if '@' + f + ';' in text else f

c = '#include <stdio.h>\n#include "purr/embed.h"\nint main(void) {\n'
cs = ''
for s, fields in structs.items():
    c += f'printf("{s} %d\\n", (int)sizeof({s}));\n'
    cs += f'{{ {s} v = default; byte* at = (byte*)&v; Console.WriteLine($"{s} {{sizeof({s})}}");\n'
    for fixed, f in fields:
        c += f'printf("{s}.{f} %d\\n", (int)offsetof({s}, {f}));\n'
        cs += (f'Console.WriteLine($"{s}.{f} {{(byte*)v.{word(f)} - at}}");\n' if fixed
               else f'Console.WriteLine($"{s}.{f} {{(byte*)&v.{word(f)} - at}}");\n')
    cs += '}\n'
c += 'return 0; }\n'

MATCH = r'''
static int Match(string folder)
{
    string One(string pattern) { var all = Directory.GetFiles(folder, pattern); return all.Length == 1 ? all[0] : throw new Exception($"{all.Length} files like {pattern}"); }
    string end = OperatingSystem.IsWindows() ? "dll" : OperatingSystem.IsMacOS() ? "dylib" : "so";
    nint host = NativeLibrary.Load(One((OperatingSystem.IsWindows() ? "" : "lib") + "purr_embed." + end)), game = NativeLibrary.Load(One("game-*." + end));
    NativeLibrary.SetDllImportResolver(typeof(P).Assembly, (name, _, _) => name == Library ? host : 0);
    foreach (string f in Functions) if (!NativeLibrary.TryGetExport(host, f, out _)) { Console.WriteLine($"FAIL: the library has no {f}"); return 1; }
    if (purr_embed_abi() != PURR_EMBED_ABI) { Console.WriteLine($"FAIL: the library's interface is {purr_embed_abi()}, the bindings' {PURR_EMBED_ABI}"); return 1; }
    string[] words = ["check", "--seed", "7", "--data-dir", Path.Combine(Path.GetTempPath(), "purr-bindings-check"), "--start"];
    byte** argv = stackalloc byte*[words.Length + 1];
    for (int i = 0; i < words.Length; i++) argv[i] = (byte*)Marshal.StringToCoTaskMemUTF8(words[i]);
    argv[words.Length] = null;
    var packs = Directory.GetFiles(folder, "pack-*"); byte[] pack = packs.Length > 0 ? File.ReadAllBytes(packs[0]) : [];
    purr_embed* e;
    fixed (byte* p = pack)
    {
        purr_embed_desc desc = default;
        desc.game = ((delegate* unmanaged[Cdecl]<purr_host_game*>)NativeLibrary.GetExport(game, "purr_host_library"))();
        desc.pack = p; desc.pack_size = (nuint)pack.Length; desc.argc = words.Length; desc.argv = argv; desc.game_name = argv[0];
        e = purr_embed_create(&desc);
    }
    if (e == null) { Console.WriteLine("FAIL: no match: " + Marshal.PtrToStringUTF8((nint)purr_embed_problems(null))); return 1; }
    purr_embed_travel_keep(e, 1);
    purr_embed_input nothing = default; purr_embed_travel travel; purr_embed_status status;
    for (int frame = 1; frame <= 240; frame++)
    {
        purr_embed_frame(e, 1 / 60f, &nothing, 640, 480);
        if (frame % 60 != 0) continue;
        bool paused = purr_embed_pause(e, true);
        purr_embed_frame(e, 0, &nothing, 640, 480);
        purr_embed_travel_of(e, &travel); purr_embed_status_of(e, &status);
        if (!paused || travel.hash == 0) { Console.WriteLine("FAIL: the match wouldn't pause: " + Marshal.PtrToStringUTF8((nint)travel.why)); return 1; }
        purr_embed_pause(e, false);
        Console.WriteLine($"world {frame} {travel.hash:x16}");
    }
    purr_embed_destroy(e);
    return 0;
}
'''

work = tempfile.mkdtemp(prefix='purr-bindings-')
try:
    with open(os.path.join(work, 'layout.c'), 'w') as f:
        f.write(c)
    program = os.path.join(work, 'layout.exe')
    subprocess.run([os.environ.get('CC', 'clang'), '-std=c17', '-I' + os.path.join(ROOT, 'platform', 'include'),
                    '-I' + os.path.join(ROOT, 'engine', 'include'), os.path.join(work, 'layout.c'), '-o', program], check=True)
    want = dict(l.split() for l in subprocess.run([program], check=True, capture_output=True, text=True).stdout.splitlines())

    here = os.path.join(work, 'check')
    os.makedirs(here)
    shutil.copy(BINDINGS, here)
    with open(os.path.join(here, 'check.csproj'), 'w') as f:
        f.write('<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net10.0</TargetFramework>'
                '<AllowUnsafeBlocks>true</AllowUnsafeBlocks><ImplicitUsings>enable</ImplicitUsings></PropertyGroup></Project>')
    with open(os.path.join(here, 'Program.cs'), 'w') as f:
        f.write('using System.Runtime.InteropServices; using Purr; using static Purr.Cheetah;\nstatic unsafe class P {\n'
                'static readonly string[] Functions = [' + ', '.join(f'"{n}"' for n in functions) + '];\n'
                'static int Main(string[] args) {\n' + cs + 'return args.Length > 0 ? Match(args[0]) : 0;\n}' + MATCH + '}\n')
    ran = subprocess.run(['dotnet', 'run', '-c', 'Release', '--project', here, '--']
                         + ([os.path.abspath(a.match)] if a.match else []), capture_output=True, text=True)
    lines = [l.split() for l in ran.stdout.splitlines()]
    got = {l[0]: l[1] for l in lines if len(l) == 2}
    bad = [f'{n}: C says {want.get(n)}, C# {got.get(n)}' for n in want if want[n] != got.get(n)]
    if ran.returncode or bad:
        sys.exit('\n'.join([ran.stdout[-3000:] + ran.stderr[-3000:], 'FAIL', *bad]))
    print(f'{len(structs)} structs and their {len(want) - len(structs)} fields are where C has them')
    if a.match:
        worlds = {int(l[1]): l[2] for l in lines if len(l) == 3 and l[0] == 'world'}
        if worlds != WORLDS:
            sys.exit(f'FAIL: C# ran another match than C: {worlds}, not {WORLDS}')
        print(f'{len(functions)} functions are in the library, and its match is the one C runs')
    print('PASS')
finally:
    shutil.rmtree(work, ignore_errors=True)
