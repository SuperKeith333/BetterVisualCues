using System.Collections.Generic;
using System.Reflection;
using BepInEx.Configuration;
using HarmonyLib;
using UnityEngine;

public class VisualCuesConfig
{
    public readonly ConfigEntry<KeyCode>? reloadKey;
    public readonly ConfigEntry<bool>? enableAncientIdlePulse;
    public readonly ConfigEntry<bool>? enableCursedSkullPulse;

    public VisualCuesConfig(ConfigFile cfg)
    {
        cfg.SaveOnConfigSet = false;

        reloadKey = cfg.Bind(
            "General",
            "Reload Animations Keybind",
            KeyCode.End,
            "Reloads the Animations json files as well as any registered asset bundles"
        );

        enableAncientIdlePulse = cfg.Bind(
            "General",
            "Enable Ancient Idol Pulse",
            true,
            "Toggles the Pulsing Animation for the Ancient Idol's gems"
        );

        enableCursedSkullPulse = cfg.Bind(
            "General",
            "Enable Cursed Skull Pulse",
            true,
            "Toggles the Pulsing Animation for the Cursed Skull"
        );

        ClearOrphanedEntires(cfg);
        cfg.Save();

        cfg.SaveOnConfigSet = true;
    }

    private static void ClearOrphanedEntires(ConfigFile cfg)
    {
        PropertyInfo orphanedEntriesProp = AccessTools.Property(
            typeof(ConfigFile),
            "OrphanedEntries"
        );
        var orphanedEntries =
            (Dictionary<ConfigDefinition, string>)orphanedEntriesProp.GetValue(cfg);
        orphanedEntries.Clear();
    }
}
