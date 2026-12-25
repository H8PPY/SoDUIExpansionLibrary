using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace SoD_UIExpansionLibrary
{
    [BepInEx.BepInPlugin("com.H8PPY.SoDUIExpansionLibrary", "UIExpansionLibrary", "1.0.0")]
    public class Main : BepInEx.BaseUnityPlugin
    {
        internal static BepInEx.Logging.ManualLogSource BepLogger;
        internal static AssetBundle CurrentUIBundle { get; set; }
        internal static UiOptions CurrentUIOptions;
        private void Awake()
        {
            Logger.LogInfo("UIExpansionLibrary: Awoken.");
            BepLogger = Logger;

            CurrentUIBundle = AssetBundle.LoadFromMemory(Properties.Resources.PfUiMenuBundle);
            if (CurrentUIBundle == null) UiAPI.ReportError(0, "CurrentUIBundle is null, for SOME reason.");
            HarmonyLib.Harmony harmony = new HarmonyLib.Harmony("com.H8PPY.SoDUIExpansionLibrary");
            harmony.PatchAll();
        }
    }

    [HarmonyLib.HarmonyPatch(typeof(UiOptions), "Initialize")]
    internal static class UiOptionsPatch
    {
        [HarmonyLib.HarmonyPostfix]
        static void Postfix(UiOptions __instance)
        {
            Main.BepLogger.LogInfo("UIExpansionLibrary: UiOptions.Initialize() called");
            UiAPI.SetupCoreAPI(__instance);
            Main.CurrentUIOptions = __instance;
        }
    }

    [HarmonyLib.HarmonyPatch(typeof(KAToggleButton), nameof(KAToggleButton.OnChecked))]
    internal static class OnKAToggleButtonChecked
    {
        [HarmonyLib.HarmonyPostfix]
        static void Postfix(KAToggleButton __instance)
        {
            // HACK: I really do not know how they make the buttons do stuff.
            if (Main.CurrentUIOptions == null || Main.CurrentUIOptions.GetVisibility() == false) return;

            // FIXME: For some reason, the default TabPageAudioVisual element when opening the options menu is hidden
            // I don't know exactly why other than this code, so might as well fix it at some point.
            if (__instance.name == "TglTabMods" && __instance.IsChecked()) // Fix from Vision009Crash suggestion.
            {
                UiAPI.PageHolder?.gameObject.SetActive(true);

                Main.CurrentUIOptions?.transform.TryFind<Transform>("Anchor-Center/TabPageGameplay")?.gameObject.SetActive(false);
                Main.CurrentUIOptions?.transform.TryFind<Transform>("Anchor-Center/TabPageAccount")?.gameObject.SetActive(false);
                Main.CurrentUIOptions?.transform.TryFind<Transform>("Anchor-Center/TabPageAudioVisual")?.gameObject.SetActive(false);
            }
            if (__instance.name == "TglTabGameplay" || __instance.name == "TglTabAccount" || __instance.name == "TglTabAudioVisual") 
                UiAPI.PageHolder?.gameObject.SetActive(false);
        }
    }
}
