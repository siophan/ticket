// Patches the Steamworks.NET stub DLL (AssetRipper stub: every method returns default) so that Steam reports
// "not available" instead of "started": SteamAPI.InitEx -> k_ESteamAPIInitResult_NoSteamClient + message,
// SteamAPI.Init / IsSteamRunning -> false. With the stub's default (0 = OK) SteamService believed Steam had
// started and hit a NullReferenceException in Shutdown on quit. Usage: SteamStubPatch <in.dll> <out.dll>
using System;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;

static class SteamStubPatch
{
    static int Main(string[] args)
    {
        var resolver = new DefaultAssemblyResolver();
        resolver.AddSearchDirectory(System.IO.Path.GetDirectoryName(System.IO.Path.GetFullPath(args[0])));
        var asm = AssemblyDefinition.ReadAssembly(args[0], new ReaderParameters { AssemblyResolver = resolver });
        var api = asm.MainModule.GetType("Steamworks.SteamAPI");
        if (api == null) { Console.Error.WriteLine("Steamworks.SteamAPI not found"); return 1; }
        int patched = 0;
        foreach (var m in api.Methods.Where(m => m.HasBody))
        {
            if (m.Name == "InitEx" && m.Parameters.Count >= 1 && m.Parameters.Last().ParameterType.IsByReference)
            {
                var body = Reset(m);
                var il = body.GetILProcessor();
                var msg = m.Parameters.Last();
                il.Emit(OpCodes.Ldarg, msg);
                il.Emit(OpCodes.Ldstr, "Steamworks.NET stub (recovery build): no Steam client");
                il.Emit(OpCodes.Stind_Ref);
                il.Emit(OpCodes.Ldc_I4_2); // k_ESteamAPIInitResult_NoSteamClient
                il.Emit(OpCodes.Ret);
                patched++;
            }
            else if ((m.Name == "Init" || m.Name == "IsSteamRunning") && m.ReturnType.MetadataType == MetadataType.Boolean)
            {
                var il = Reset(m).GetILProcessor();
                il.Emit(OpCodes.Ldc_I4_0);
                il.Emit(OpCodes.Ret);
                patched++;
            }
        }
        asm.Write(args[1]);
        Console.WriteLine($"patched {patched} SteamAPI methods -> {args[1]}");
        return patched > 0 ? 0 : 1;
    }

    static MethodBody Reset(MethodDefinition m)
    {
        m.Body.Instructions.Clear();
        m.Body.ExceptionHandlers.Clear();
        m.Body.Variables.Clear();
        m.Body.InitLocals = false;
        return m.Body;
    }
}
