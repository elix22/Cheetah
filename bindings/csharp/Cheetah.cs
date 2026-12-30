// Written by bindings/generate.py from platform/include/purr/embed.h, which says what everything here does. Don't edit.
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

    public const uint PURR_EMBED_ABI = 70;
    public const uint PURR_EMBED_TOUCHES = 32;
    public const uint PURR_EMBED_TRAVEL_TEXT = 128;
    public const uint PURR_EMBED_CHECKPOINT_TEXT = 512;
    public const uint PURR_EMBED_CHECKPOINT_LOST = 256;
    public const uint PURR_TRAVEL_CAN_PAUSE = 1;
    public const uint PURR_TRAVEL_CAN_BACK = 2;
    public const uint PURR_TRAVEL_CAN_STEP = 4;
    public const uint PURR_TRAVEL_CAN_CONTINUE = 8;
    public const uint PURR_TRAVEL_CAN_SAVE = 16;
    public const uint PURR_TRAVEL_CAN_OPEN = 32;
    public const uint PURR_EMBED_NETWORK_IDLE = 0;
    public const uint PURR_EMBED_NETWORK_HOST = 1;
    public const uint PURR_EMBED_NETWORK_JOIN = 2;

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern uint purr_embed_abi();

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern purr_embed* purr_embed_create(purr_embed_desc* desc);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern void purr_embed_destroy(purr_embed* e);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern double purr_embed_frame(purr_embed* e, float seconds, purr_embed_input* input, float width, float height);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)] [return: M(U.I1)]
    public static extern bool purr_embed_frame_begin(purr_embed* e, float seconds, purr_embed_input* input, float width, float height);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)] [return: M(U.I1)]
    public static extern bool purr_embed_frame_ready(purr_embed* e, [M(U.I1)] bool wait);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern void purr_embed_player_camera(purr_embed* e, double x, double y, double z, double pitch, double yaw, double roll, float field_of_view, float aspect, float near_clip, float far_clip, float half_height, [M(U.I1)] bool orthographic);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern void purr_embed_status_of(purr_embed* e, purr_embed_status* @out);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern byte* purr_embed_view(purr_embed* e, uint* size);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern void purr_embed_view_want(purr_embed* e, ulong* bits, uint types, ulong* local, ulong* prefabs, uint prefab_count);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)] [return: M(U.I1)]
    public static extern bool purr_embed_view_again(purr_embed* e);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern void purr_embed_hear_again(purr_embed* e, uint* events, uint count);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern byte* purr_embed_view_more(purr_embed* e, ulong* bits, uint types, uint* size);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern byte* purr_embed_inspect(purr_embed* e, uint* size);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)] [return: M(U.I1)]
    public static extern bool purr_embed_late_views(purr_embed* e, purr_entity* entities, uint entity_count, [M(U.I1)] bool rebuild);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)] [return: M(U.I1)]
    public static extern bool purr_embed_view_pass(purr_embed* e, uint pass);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern uint purr_embed_view_passes(purr_embed* e);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern byte* purr_embed_view_verified(purr_embed* e, uint* size);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern byte* purr_embed_schema(purr_embed* e, uint* size);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)] [return: M(U.I1)]
    public static extern bool purr_embed_log_next(purr_embed* e, purr_embed_said* @out);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern byte* purr_embed_problems(purr_embed* e);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern byte* purr_embed_built_by();

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern void purr_embed_reload_check(purr_embed* e);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern byte* purr_embed_edits_next(purr_embed* e);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)] [return: M(U.I1)]
    public static extern bool purr_embed_edits_take(purr_embed* e, byte* line);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern byte* purr_embed_carry(purr_embed* e, uint* size);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)] [return: M(U.I1)]
    public static extern bool purr_embed_carried(purr_embed* e, byte* bytes, uint size);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern byte* purr_embed_input_kept(purr_embed* e, uint* size);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)] [return: M(U.I1)]
    public static extern bool purr_embed_input_again(purr_embed* e, byte* bytes, uint size);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern byte* purr_embed_console(purr_embed* e, byte* line, uint mode);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)] [return: M(U.I1)]
    public static extern bool purr_embed_command(purr_embed* e, uint type, ulong target_birth, ulong target_lineage, void* value, uint size);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)] [return: M(U.I1)]
    public static extern bool purr_embed_host_command(purr_embed* e, uint type, void* value, uint size);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern byte* purr_embed_refused(purr_embed* e);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)] [return: M(U.I1)]
    public static extern bool purr_embed_opening(purr_embed* e, uint type, void* value, uint size);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern uint purr_embed_opening_take(purr_embed* e, byte* @out, uint room);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)] [return: M(U.I1)]
    public static extern bool purr_embed_local_object(purr_embed* e, uint type, uint offset, ulong birth, ulong lineage, uint @object);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)] [return: M(U.I1)]
    public static extern bool purr_embed_local_value(purr_embed* e, uint type, ulong birth, ulong lineage, void* value, uint size);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)] [return: M(U.I1)]
    public static extern bool purr_embed_local_field(purr_embed* e, uint type, uint offset, ulong birth, ulong lineage, void* value, uint size);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern byte* purr_embed_read_local_field(purr_embed* e, uint type, uint offset, ulong birth, ulong lineage, uint* size);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern purr_embed* purr_embed_workers_create(purr_host_game* game, ulong shape);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern void purr_embed_workers_frame(purr_embed* e);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern ulong purr_embed_work(purr_embed* e, uint worker, uint priority, void* value, uint size);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern ulong purr_embed_work_again(purr_embed* e, byte* worker, ulong shape, uint priority, void* value, uint size);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern purr_embed_work_state purr_embed_work_result(purr_embed* e, ulong work, byte** result, uint* size);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern ulong purr_embed_work_next(purr_embed* e);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern void purr_embed_work_end(purr_embed* e, ulong work);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern void purr_embed_work_priority(purr_embed* e, ulong work, uint priority);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern uint purr_embed_request(purr_embed* e, purr_session_request_kind kind, byte* text, uint number);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)] [return: M(U.I1)]
    public static extern bool purr_embed_session_next(purr_embed* e, purr_embed_session_event* @out);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern uint purr_embed_player_at(purr_embed* e, uint place);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern byte* purr_embed_words(purr_embed* e, purr_embed_words_kind kind);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern void purr_embed_travel_of(purr_embed* e, purr_embed_travel* @out);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern void purr_embed_travel_keep(purr_embed* e, float seconds);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)] [return: M(U.I1)]
    public static extern bool purr_embed_pause(purr_embed* e, [M(U.I1)] bool paused);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)] [return: M(U.I1)]
    public static extern bool purr_embed_step(purr_embed* e);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)] [return: M(U.I1)]
    public static extern bool purr_embed_show(purr_embed* e, uint tick);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)] [return: M(U.I1)]
    public static extern bool purr_embed_continue(purr_embed* e);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)] [return: M(U.I1)]
    public static extern bool purr_embed_match_field(purr_embed* e, uint type, uint offset, ulong birth, ulong lineage, void* value, uint size);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern byte* purr_embed_recording(purr_embed* e, uint* size);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)] [return: M(U.I1)]
    public static extern bool purr_embed_replay(purr_embed* e, byte* data, uint size);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern void purr_embed_replay_end(purr_embed* e);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)] [return: M(U.I1)]
    public static extern bool purr_embed_checkpoint_save(purr_embed* e, byte* folder, byte* name, purr_embed_checkpoint* @out);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)] [return: M(U.I1)]
    public static extern bool purr_embed_checkpoint_go(purr_embed* e, byte* folder, byte* name, purr_embed_checkpoint* @out);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern byte* purr_embed_checkpoint_save_bytes(purr_embed* e, uint* size, purr_embed_checkpoint* @out);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)] [return: M(U.I1)]
    public static extern bool purr_embed_checkpoint_load_bytes(purr_embed* e, byte* bytes, uint size, purr_embed_checkpoint* @out);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern void purr_embed_background(purr_embed* e, [M(U.I1)] bool background);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern void purr_embed_profile(purr_embed* e, [M(U.I1)] bool on);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern byte* purr_embed_profile_window(purr_embed* e, float seconds, uint* size);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern void purr_embed_profile_clear(purr_embed* e);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern void purr_embed_profile_of(purr_embed* e, purr_embed_profile_totals* @out);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern void purr_embed_desync_check(purr_embed* e, [M(U.I1)] bool on);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern void purr_embed_correction_smoothing(purr_embed* e, float scale);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern void purr_embed_network_supply(purr_embed* e, [M(U.I1)] bool supplied, uint datagram);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern void purr_embed_tick_rate(purr_embed* e, uint rate);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern void purr_embed_timeout(purr_embed* e, uint seconds);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern void purr_embed_late_join(purr_embed* e, int how);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern void purr_embed_network_says_lost(purr_embed* e, [M(U.I1)] bool says);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern void purr_embed_network_reliable(purr_embed* e, uint serial, [M(U.I1)] bool reliable);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern void purr_embed_network_takes_codes(purr_embed* e, [M(U.I1)] bool takes);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)] [return: M(U.I1)]
    public static extern bool purr_embed_consensus_room(purr_embed* e, uint serial, byte* route, uint port, [M(U.I1)] bool create);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern uint purr_embed_consensus_roster(purr_embed* e, ulong* players);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern void purr_embed_consensus_registers(purr_embed* e, [M(U.I1)] bool registers);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)] [return: M(U.I1)]
    public static extern bool purr_embed_consensus_unregistered(purr_embed* e, byte* simulation, uint* players);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern void purr_embed_consensus_registered(purr_embed* e, byte* why);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern byte* purr_embed_consensus_refusal(purr_embed* e);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern void purr_embed_network_of(purr_embed* e, purr_embed_network* @out);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern void purr_embed_network_address(purr_embed* e, uint serial, byte* text);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)] [return: M(U.I1)]
    public static extern bool purr_embed_network_peer(purr_embed* e, uint serial, uint peer, [M(U.I1)] bool connected);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)] [return: M(U.I1)]
    public static extern bool purr_embed_network_failed(purr_embed* e, uint serial, uint reason, byte* message);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)] [return: M(U.I1)]
    public static extern bool purr_embed_network_place(purr_embed* e, uint serial, uint peer, byte* where);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern void purr_embed_network_self(purr_embed* e, uint number);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern uint purr_embed_network_in(purr_embed* e, uint serial, byte* records, uint size);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern byte* purr_embed_network_out(purr_embed* e, uint* size);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern void purr_embed_authenticates(purr_embed* e, byte who);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)] [return: M(U.I1)]
    public static extern bool purr_embed_proof_wanted(purr_embed* e);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern void purr_embed_prove(purr_embed* e, byte* proof, uint size);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
    public static extern void purr_embed_prove_failed(purr_embed* e, byte* message);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)] [return: M(U.I1)]
    public static extern bool purr_embed_check_next(purr_embed* e, purr_embed_check* @out);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl)] [return: M(U.I1)]
    public static extern bool purr_embed_check_answer(purr_embed* e, ulong id, byte* account, uint size, byte* message);
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct purr_embed_desc
{
    public purr_host_game* game;
    public byte* pack;
    public nuint pack_size;
    public int tick_rate;
    public int argc;
    public byte** argv;
    public byte* game_name;
    public byte* relay;
    public byte* library_dir;
    public byte* project_key;
    public byte start_held;
    public byte* build_hint;
}

public struct purr_embed { }

[StructLayout(LayoutKind.Sequential)]
public unsafe struct purr_embed_input
{
    public fixed byte keys[16];
    public float mouse_x;
    public float mouse_y;
    public float wheel_x;
    public float wheel_y;
    public float moved_x;
    public float moved_y;
    public uint mouse_buttons;
    public byte mouse_locked;
    public byte gamepad;
    public byte touchscreen;
    public byte pad_;
    public float left_x;
    public float left_y;
    public float right_x;
    public float right_y;
    public float left_trigger;
    public float right_trigger;
    public uint gamepad_buttons;
    public uint text_count;
    public fixed uint text[32];
    public uint touch_count;
    public touches_array touches;
    public fixed byte keys_pressed[16];
    public uint mouse_pressed;
    public uint gamepad_pressed;
    [InlineArray(32)] public struct touches_array { purr_embed_touch first; }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct purr_embed_status
{
    public uint state;
    public uint reason;
    public uint player;
    public uint ping_ms;
    public uint verified_tick;
    public uint predicted_tick;
    public uint delay_ticks;
    public uint resyncs;
    public uint world_resends;
    public uint repairs;
    public ulong sent_bytes;
    public ulong received_bytes;
    public byte server;
    public byte open;
    public byte consensus;
    public fixed byte purr_pad[1];
    public fixed byte room[64];
    public fixed byte message[256];
    public byte quit;
    public byte start_held;
    public ushort match;
    public uint disconnects;
    public uint again_ticks;
    public uint sent_rate;
    public uint received_rate;
    public uint again_rate;
    public uint ahead_ticks;
    public float join_progress;
    public fixed byte purr_pad_end[4];
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct purr_entity
{
    public ulong birth;
    public ulong lineage;
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct purr_embed_said
{
    public uint weight;
    public uint kind;
    public uint size;
    public uint line;
    public byte* text;
    public byte* file;
}

public struct purr_host_game { }

[StructLayout(LayoutKind.Sequential)]
public unsafe struct purr_embed_session_event
{
    public uint kind;
    public uint number;
    public uint request;
    public byte ok;
    public fixed byte purr_pad[3];
    public fixed byte room[64];
    public fixed byte text[256];
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct purr_embed_travel
{
    public uint state;
    public uint first;
    public uint kept;
    public uint last;
    public uint shown;
    public uint tick_rate;
    public uint @checked;
    public uint differs;
    public uint unreadable;
    public byte playing;
    public byte other_build;
    public byte background;
    public byte followed;
    public ulong hash;
    public ulong expected;
    public ulong got;
    public fixed byte why[128];
    public fixed byte refused[128];
    public uint fields_reset;
    public uint entities_dropped;
    public uint tasks_dropped;
    public uint can;
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct purr_embed_checkpoint
{
    public uint tick;
    public uint fields_reset;
    public uint entities_dropped;
    public uint tasks_dropped;
    public byte converted;
    public byte reopen;
    public fixed byte purr_pad[2];
    public fixed byte lost[256];
    public fixed byte said[512];
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct purr_embed_profile_totals
{
    public uint ticks;
    public uint ticks_again;
    public uint rollbacks;
    public uint pad_;
    public double systems_ms;
    public double after_ms;
    public double again_ms;
    public double rollback_ms;
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct purr_embed_network
{
    public uint ask;
    public uint serial;
    public uint port;
    public uint datagram;
    public byte supplied;
    public byte connected;
    public byte moved;
    public byte migrates;
    public fixed byte text[256];
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct purr_embed_check
{
    public ulong id;
    public byte* proof;
    public uint size;
    public uint peer;
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct purr_embed_touch
{
    public uint phase;
    public uint source;
    public float x;
    public float y;
}

public enum purr_touch_phase : uint
{
    PURR_TOUCH_BEGAN = 0,
    PURR_TOUCH_MOVED = 1,
    PURR_TOUCH_ENDED = 2,
    PURR_TOUCH_CANCELED = 3,
}

public enum purr_session_state : uint
{
    PURR_SESSION_OFFLINE = 0,
    PURR_SESSION_CONNECTING = 1,
    PURR_SESSION_CONNECTED = 2,
}

public enum purr_disconnect_reason : uint
{
    PURR_DISCONNECT_LEFT = 0,
    PURR_DISCONNECT_TIMED_OUT = 1,
    PURR_DISCONNECT_WRONG_BUILD = 2,
    PURR_DISCONNECT_SERVER_LEFT = 3,
    PURR_DISCONNECT_FAILED = 4,
    PURR_DISCONNECT_ENDED = 5,
    PURR_DISCONNECT_KICKED = 6,
    PURR_DISCONNECT_BANNED = 7,
    PURR_DISCONNECT_FULL = 8,
    PURR_DISCONNECT_CLOSED = 9,
    PURR_DISCONNECT_DENIED = 10,
}

public enum purr_session_request_kind : uint
{
    PURR_REQUEST_NONE = 0,
    PURR_REQUEST_START = 1,
    PURR_REQUEST_JOIN = 2,
    PURR_REQUEST_CONNECT = 3,
    PURR_REQUEST_LEAVE = 4,
    PURR_REQUEST_OPEN = 5,
    PURR_REQUEST_CLOSE = 6,
    PURR_REQUEST_KICK = 7,
    PURR_REQUEST_KICK_ALL = 8,
    PURR_REQUEST_END = 9,
    PURR_REQUEST_COPY = 10,
    PURR_REQUEST_WATCH = 11,
    PURR_REQUEST_UNWATCH = 12,
    PURR_REQUEST_BAN = 13,
    PURR_REQUEST_UNBAN = 14,
    PURR_REQUEST_QUIT = 15,
}

public enum purr_embed_weight : uint
{
    PURR_EMBED_LINE = 0,
    PURR_EMBED_WARNING = 1,
    PURR_EMBED_ERROR = 2,
    PURR_EMBED_QUIET = 3,
}

public enum purr_embed_log_kind : uint
{
    PURR_EMBED_LOG_GAME = 1,
    PURR_EMBED_LOG_PROBLEM = 2,
    PURR_EMBED_LOG_RELOADED = 3,
    PURR_EMBED_LOG_STARTED_OVER = 4,
    PURR_EMBED_LOG_NOTICE = 5,
    PURR_EMBED_LOG_GAME_ERROR = 6,
}

public enum purr_console_mode : uint
{
    PURR_CONSOLE_RUN = 0,
    PURR_CONSOLE_HINT = 1,
    PURR_CONSOLE_NEXT = 2,
    PURR_CONSOLE_PREVIOUS = 3,
    PURR_CONSOLE_UP = 4,
    PURR_CONSOLE_DOWN = 5,
    PURR_CONSOLE_SUBMIT = 6,
    PURR_CONSOLE_OPEN = 7,
    PURR_CONSOLE_SHORTCUT = 8,
    PURR_CONSOLE_DUMP = 9,
    PURR_CONSOLE_RESTORE = 10,
    PURR_CONSOLE_LOCAL = 11,
    PURR_CONSOLE_CLEAR_LOCALS = 12,
    PURR_CONSOLE_LOCAL_OK = 13,
}

public enum purr_embed_work_state : uint
{
    PURR_EMBED_WORK_UNKNOWN = 0,
    PURR_EMBED_WORK_PENDING = 1,
    PURR_EMBED_WORK_RESULT = 2,
    PURR_EMBED_WORK_REFUSED = 3,
}

public enum purr_embed_session_kind : uint
{
    PURR_EMBED_SESSION_CONNECTED = 1,
    PURR_EMBED_SESSION_DISCONNECTED = 2,
    PURR_EMBED_SESSION_ROOM = 3,
    PURR_EMBED_SESSION_JOINED = 4,
    PURR_EMBED_SESSION_LEFT = 5,
    PURR_EMBED_SESSION_HOST = 6,
    PURR_EMBED_SESSION_ASKED = 7,
}

public enum purr_embed_words_kind : uint
{
    PURR_WORDS_SESSION = 0,
    PURR_WORDS_TRAVEL = 1,
    PURR_WORDS_TRAVEL_NOTE = 2,
}

public enum purr_embed_travel_state : uint
{
    PURR_TRAVEL_OFF = 0,
    PURR_TRAVEL_NONE = 1,
    PURR_TRAVEL_LIVE = 2,
    PURR_TRAVEL_PAUSED = 3,
    PURR_TRAVEL_REPLAY = 4,
}

public enum purr_embed_who : uint
{
    PURR_EMBED_WHO_ANYONE = 0,
    PURR_EMBED_WHO_CHECKED = 1,
    PURR_EMBED_WHO_NETWORK = 2,
}
