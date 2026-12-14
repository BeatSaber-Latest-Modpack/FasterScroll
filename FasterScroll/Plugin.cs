using System;
using System.Reflection;
using IPA;
using UnityEngine;
using IPALogger = IPA.Logging.Logger;
using BeatSaberMarkupLanguage.Settings;
using BeatSaberMarkupLanguage.Util;
using IPA.Config;
using IPA.Config.Stores;

namespace FasterScroll
{
    [Plugin(RuntimeOptions.SingleStartInit)]
    public class Plugin
    {
        public const string HarmonyId = "com.github.Aryetis.FasterScroll";
        internal static readonly HarmonyLib.Harmony harmony = new HarmonyLib.Harmony(HarmonyId);

        internal static Plugin Instance { get; private set; }
        internal static IPALogger Log { get; private set; }

        [Init]
        public Plugin(IPALogger logger, Config conf)
        {
            Instance = this;
            Plugin.Log = logger;
            Plugin.Log?.Debug("Logger initialized.");
            PluginConfig.Instance = conf.Generated<PluginConfig>();
        }

        private static bool m_bSettingsRegistered;

        // BSMLSettings is Zenject-backed and unavailable until the main menu initializes
        private static void OnMainMenuInitializing()
        {
            MainMenuAwaiter.MainMenuInitializing -= OnMainMenuInitializing;
            if (m_bSettingsRegistered)
                return;
            BSMLSettings.Instance.AddSettingsMenu("FasterScroll", "FasterScroll.Views.Settings.bsml", PluginSettings.instance);
            m_bSettingsRegistered = true;
        }

#region Disableable
        [OnStart]
        public void OnApplicationStart()
        {
            new GameObject("FasterScrollController").AddComponent<FasterScrollController>();
            MainMenuAwaiter.MainMenuInitializing += OnMainMenuInitializing;
            ApplyHarmonyPatches();
        }

        [OnExit]
        public void OnApplicationQuit()
        {
            MainMenuAwaiter.MainMenuInitializing -= OnMainMenuInitializing;
            try
            {
                if (m_bSettingsRegistered)
                    BSMLSettings.Instance.RemoveSettingsMenu(PluginSettings.instance);
            }
            catch (Exception ex) { Plugin.Log?.Debug(ex); }
            RemoveHarmonyPatches();
        }
#endregion

#region Harmony
        internal static void ApplyHarmonyPatches()
        {
            try
            {
                Plugin.Log?.Debug("Applying Harmony patches.");
                harmony.PatchAll(Assembly.GetExecutingAssembly());
            }
            catch (Exception ex)
            {
                Plugin.Log?.Error("Error applying Harmony patches: " + ex.Message);
                Plugin.Log?.Debug(ex);
            }
        }

        internal static void RemoveHarmonyPatches()
        {
            try
            {
                // Removes all patches with this HarmonyId
                //harmony.UnpatchAll(HarmonyId);
                harmony.UnpatchSelf();
            }
            catch (Exception ex)
            {
                Plugin.Log?.Error("Error removing Harmony patches: " + ex.Message);
                Plugin.Log?.Debug(ex);
            }
        }
#endregion
    }
}
