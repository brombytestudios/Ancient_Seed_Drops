// Ancient Seed Drops: gefaellte Uralte Baeume (SwampTree1, auch aus PlantEverythings "Ancient Sapling") lassen mit
// einer Chance Uralte Samen (AncientSeed) fallen.
// Valheim 1.0.32: TreeBase.RPC_Damage ruft beim Faellen genau einmal TreeBase.SpawnLog(Vector3) auf, nur beim
// Besitzer des Baums (meist der Spieler, der faellt; bei NetworkPerformanceSystem an der Spawn auch der Server).
// Ein Harmony-Postfix darauf wuerfelt die Samen und legt sie wie Valheims eigene Beute an den Stamm.
// Gebaut mit csc (.NET Framework 4, C# 5): Tools\AncientSeedDrops\Build-AncientSeedDrops.ps1
using System;
using System.Collections.Generic;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace Senfdeckel.AncientSeedDrops
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public class AncientSeedDropsPlugin : BaseUnityPlugin
    {
        public const string PluginGuid = "senfdeckel.ancientseeddrops";
        public const string PluginName = "Ancient Seed Drops";
        public const string PluginVersion = "1.0.0";

        static ManualLogSource log;
        static ConfigEntry<bool> cfgEnabled;
        static ConfigEntry<string> cfgTrees;
        static ConfigEntry<string> cfgItem;
        static ConfigEntry<float> cfgChance;
        static ConfigEntry<int> cfgMin;
        static ConfigEntry<int> cfgMax;
        static HashSet<string> trees = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        static bool warnedItem;
        static bool warnedError;

        void Awake()
        {
            log = Logger;
            cfgEnabled = Config.Bind("Drops", "Enabled", true, "An: gefaellte Baeume aus der Liste lassen Samen fallen.");
            cfgTrees = Config.Bind("Drops", "Trees", "SwampTree1",
                "Prefab-Namen der Baeume, durch Komma getrennt. SwampTree1 = Uralter Baum (Sumpf, auch aus dem Ancient Sapling).");
            cfgItem = Config.Bind("Drops", "Item", "AncientSeed", "Prefab-Name des Gegenstands, der faellt.");
            cfgChance = Config.Bind("Drops", "Chance", 0.5f,
                new ConfigDescription("Chance pro gefaelltem Baum (0 bis 1).", new AcceptableValueRange<float>(0f, 1f)));
            cfgMin = Config.Bind("Drops", "Amount min", 1,
                new ConfigDescription("Mindestanzahl, wenn die Chance trifft.", new AcceptableValueRange<int>(1, 20)));
            cfgMax = Config.Bind("Drops", "Amount max", 2,
                new ConfigDescription("Hoechstanzahl, wenn die Chance trifft.", new AcceptableValueRange<int>(1, 20)));
            ParseTrees();
            cfgTrees.SettingChanged += delegate { ParseTrees(); };

            var target = AccessTools.Method(typeof(TreeBase), "SpawnLog", new[] { typeof(Vector3) });
            if (target == null)
            {
                Logger.LogWarning("TreeBase.SpawnLog nicht gefunden (anderes Valheim-Update?). Es fallen keine Samen.");
                return;
            }
            new Harmony(PluginGuid).Patch(target, null, new HarmonyMethod(typeof(AncientSeedDropsPlugin), "SpawnLogPostfix"));
            Logger.LogInfo("Aktiv: " + cfgItem.Value + " aus " + cfgTrees.Value + ", Chance " + cfgChance.Value +
                           ", Anzahl " + cfgMin.Value + "-" + cfgMax.Value);
        }

        static void ParseTrees()
        {
            var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string part in (cfgTrees.Value ?? string.Empty).Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries))
                set.Add(part.Trim());
            trees = set;
        }

        static string PrefabName(string objectName)
        {
            int i = objectName.IndexOf('(');
            return (i > 0 ? objectName.Substring(0, i) : objectName).Trim();
        }

        static void SpawnLogPostfix(TreeBase __instance)
        {
            try
            {
                if (!cfgEnabled.Value || __instance == null) return;
                string name = PrefabName(__instance.gameObject.name);
                if (!trees.Contains(name)) return;
                if (UnityEngine.Random.value >= cfgChance.Value) return;

                GameObject prefab = null;
                if (ObjectDB.instance != null) prefab = ObjectDB.instance.GetItemPrefab(cfgItem.Value);
                if (prefab == null && ZNetScene.instance != null) prefab = ZNetScene.instance.GetPrefab(cfgItem.Value);
                if (prefab == null)
                {
                    if (!warnedItem) { warnedItem = true; log.LogWarning("Gegenstand " + cfgItem.Value + " nicht gefunden."); }
                    return;
                }

                int min = Math.Max(1, cfgMin.Value);
                int max = Math.Max(min, cfgMax.Value);
                int count = UnityEngine.Random.Range(min, max + 1);
                Vector3 basePos = __instance.transform.position + Vector3.up * 1f;
                for (int n = 0; n < count; n++)
                {
                    Vector2 r = UnityEngine.Random.insideUnitCircle * 1.5f;
                    Vector3 pos = basePos + new Vector3(r.x, 0.3f * n, r.y);
                    Quaternion rot = Quaternion.Euler(0f, UnityEngine.Random.Range(0, 360), 0f);
                    UnityEngine.Object.Instantiate(prefab, pos, rot);
                }
                log.LogInfo(count + "x " + cfgItem.Value + " aus " + name);
            }
            catch (Exception e)
            {
                if (!warnedError) { warnedError = true; log.LogWarning("Fehler beim Samen-Drop: " + e.GetType().Name + ": " + e.Message); }
            }
        }
    }
}
