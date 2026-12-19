using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using Newtonsoft.Json;
using Photon.Pun;
using UnityEngine;

namespace BetterVisualCues;

// Here are some basic resources on code style and naming conventions to help
// you in your first CSharp plugin!
// https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style/coding-conventions
// https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style/identifier-names
// https://learn.microsoft.com/en-us/dotnet/standard/design-guidelines/names-of-namespaces

// The BepInAutoPlugin attribute comes from the Hamunii.BepInEx.AutoPlugin
// NuGet package, and it will generate the BepInPlugin attribute for you!
// For more info, see https://github.com/Hamunii/BepInEx.AutoPlugin

/// <summary>
/// The BepInEx plugin class of BetterVisualCues.
/// </summary>
[BepInAutoPlugin]
public partial class Plugin : BaseUnityPlugin
{
    internal static ManualLogSource Log { get; private set; } = null!;
    public static string ModLocation = "";
    private readonly Harmony _harmony = new(Id);
    public static VisualCuesConfig? boundConfig { get; private set; } = null;
    public NetworkManager networkManager = new();

    private void Awake()
    {
        // BepInEx gives us a logger which we can use to log information.
        // See https://lethal.wiki/dev/fundamentals/logging
        Log = Logger;
        ModLocation = Info.Location;

        boundConfig = new VisualCuesConfig(base.Config);

        MeshRegistry.LoadMeshes("assets/meshes");

        AnimationHandler.Init();
        AnimationHandler.registerCodeOverride("Anti-Zooka", new AntiZookaCodeOverride());
        AnimationHandler.registerCodeOverride("Cure-All", new CureAllCodeOverride());
        AnimationHandler.registerCodeOverride("RopeCannon", new RopeCannonCodeOverride());
        AnimationHandler.registerCodeOverride("ChainLauncher", new ChainLauncherCodeOverride());
        AnimationHandler.registerCodeOverride("Ancient-Idol", new AncientIdolCodeOverride());
        AnimationHandler.registerCodeOverride("Anti-Rope-Spool", new AntiRopeSpoolCodeOverride());
        AnimationHandler.registerCodeOverride("Balloon", new BalloonCodeOverride());
        AnimationHandler.registerCodeOverride("Balloon-Bunch", new BalloonBunchCodeOverride());
        AnimationHandler.registerCodeOverride("Cursed-Skull", new CursedSkullCodeOverride());

        _harmony.PatchAll(Assembly.GetExecutingAssembly());
        Log.LogInfo($"Plugin {Name} is loaded!");
    }

    void Update()
    {
        AnimationHandler.Update();

        if (Input.GetKeyDown(boundConfig!.reloadKey!.Value))
        {
            MeshRegistry.Unload();
            AnimationHandler.Unload();
            MaterialRegistry.Unload();
            MeshRegistry.reloadMeshes();
            AnimationHandler.Init();
        }
    }

    void OnDestroy()
    {
        _harmony.UnpatchSelf();
        MeshRegistry.Unload();
        AnimationHandler.Unload();
        MaterialRegistry.Unload();
        networkManager.Unload();
        Log.LogInfo($"Plugin {Name} unloaded!");
    }
}
