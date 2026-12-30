using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;
using STS2RitsuLib;
using STS2RitsuLib.Interop;
using STS2RitsuLib.Patching.Core;
using STS2RitsuLib.Patching.Models;
using System.Reflection;

namespace MySpireMod;

[ModInitializer(nameof(Initialize))]
public static class ModEntry
{
    public const string ModId = "MyMod";

    public static Logger Logger { get; private set; } = null!;

    public static bool IsDisabled { get; private set; }

    public static void Initialize()
    {
        var assembly = Assembly.GetExecutingAssembly();

        Logger = RitsuLibFramework.CreateLogger(ModId);
        ModTypeDiscoveryHub.RegisterModAssembly(ModId, assembly);

        // Call only when your mod contains C# scripts attached to .tscn scenes:
        // RitsuLibFramework.EnsureGodotScriptsRegistered(assembly, Logger);

        /*var patcher = RitsuLibFramework.CreatePatcher(ModId, "main");
        patcher.RegisterPatches<MyModPatches>();
        RitsuLibFramework.ApplyRequiredPatcher(patcher, () => IsDisabled = true);*/
    }
}