using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace SoD_UIExpansionLibrary
{
    public static class UiAPI
    {
        internal static List<Tuple<string, Transform>> CreatedMenus = new List<Tuple<string, Transform>>();

        /// <summary>
        /// This should only be touched ONLY IF your mod changes scaling/position of the interface. (making it offset)
        /// </summary>
        public static Transform ScrollViewContent;
        internal static Transform TemplateTitleLabel, TemplateSettingExpander, TemplateSettingHolder,
            TemplateToggleValue, TemplateButtonInvoke, TemplateSliderModifier, TemplateTextLabel, TemplateDropdownValue, TemplateInputValue;
        private static void FetchMenuTemplates(Transform Menu)
        {
            ScrollViewContent = Menu.Find("Scroll View/Viewport/Content");

            // Title, Expander, Holder.
            TemplateTitleLabel = ScrollViewContent.TryFind<Transform>("TemplateLabel");
            TemplateSettingExpander = ScrollViewContent.TryFind<Transform>("ModSettingExpander");
            TemplateSettingHolder = ScrollViewContent.TryFind<Transform>("ModSettingHolder");

            // UI Elements
            TemplateToggleValue = TemplateSettingHolder.TryFind<Transform>("ToggleValue");
            TemplateButtonInvoke = TemplateSettingHolder.TryFind<Transform>("ButtonInvoke");
            TemplateSliderModifier = TemplateSettingHolder.TryFind<Transform>("SliderModifier");
            TemplateTextLabel = TemplateSettingHolder.TryFind<Transform>("TextLabel");
            TemplateDropdownValue = TemplateSettingHolder.TryFind<Transform>("DropdownValue");
            TemplateInputValue = TemplateSettingHolder.TryFind<Transform>("InputValue");

            TemplateTitleLabel.gameObject.SetActive(false);
            TemplateSettingExpander.gameObject.SetActive(false);
            TemplateSettingHolder.gameObject.SetActive(false);
        }

        /// <summary>
        /// When the UiOptions menu is constructed, this event will be called. 
        /// Make sure you create your UI using this event!
        /// </summary>
        public static event Action<UiOptions> OptionsLoaded;
        internal static void InvokeOptionsLoaded(UiOptions CurrentUIOptions)
        {
            if (CurrentUIOptions == null) 
            { 
                ReportError(2, "On invoke, CurrentUIOptions is null.");
                return;
            }

            Main.BepLogger.LogInfo($"OptionsLoaded: {OptionsLoaded?.GetInvocationList().Length ?? 0} subscribers.");
            Delegate[] EventHandlers = OptionsLoaded?.GetInvocationList();
            if (EventHandlers == null || EventHandlers.Length == 0)
                return;

            foreach (Delegate Handler in EventHandlers)
            {
                try { ((Action<UiOptions>)Handler).Invoke(CurrentUIOptions); }
                catch (Exception ex)
                {
                    ReportError(3,
                        $"Subscriber of OptionsLoaded event ({Handler.Method.DeclaringType?.Name}) threw an exception!" +
                        $"\nEx: {ex}");
                }
            }
        }

        internal static Transform PageHolder { get; private set; }
        internal static void SetupCoreAPI(UiOptions CurrentUIOptions)
        {
            // If for some reason we don't have this bundle loaded, just return.
            if (Main.CurrentUIBundle == null)
            {
                ReportError(0, "CurrentUIBundle returned an invalid or non-existant object!");
                return;
            }

            Main.BepLogger.LogInfo("UIExpansionLibrary: Constructing custom menu for mods...");
            Transform AnchorCenter = CurrentUIOptions.transform.GetChild(0);
            Transform TabHolder = AnchorCenter.Find("Tabs");

            // == Menu Construction == //
            PageHolder = Transform.Instantiate(AnchorCenter.Find("TabPageAccount"), AnchorCenter);
            PageHolder.gameObject.name = "TabPageMods";

            Transform KAUIMenu = PageHolder.Find("UiSettingMenu/KAUIMenu");
            GameObject Bundle = GameObject.Instantiate(Main.CurrentUIBundle.LoadAsset<GameObject>("UIExpansionCanvas"), KAUIMenu);
            if (Bundle == null)
            {
                ReportError(1, "Bundle LoadAsset<GameObject> returned an invalid or non-existant object!");
                return;
            }
            Bundle.layer = 29;

            Canvas BundleCanvas = Bundle.GetComponent<Canvas>();
            BundleCanvas.worldCamera = Camera.allCameras[1];
            BundleCanvas.scaleFactor = 1.2f;
            BundleCanvas.sortingOrder = 1;

            RectTransform BundleRectTransform = Bundle.TryFind<RectTransform>("Scroll View");
            BundleRectTransform.sizeDelta = new Vector2(707, 520);
            BundleRectTransform.anchoredPosition = new Vector2(570, -180);
            GameObject.Destroy(KAUIMenu.Find("MenuGrid").gameObject);

            FetchMenuTemplates(Bundle.transform);
            // == Menu Construction == //

            // == Tab Construction == //
            KAToggleButton ModsTab = Transform.Instantiate(TabHolder.GetChild(1), TabHolder)
            .GetComponent<KAToggleButton>();
            Vector3 tabOriginalPos = ModsTab.transform.localPosition;
            ModsTab.transform.localPosition = new Vector3(tabOriginalPos.x, -52, tabOriginalPos.z);
            ModsTab.gameObject.name = "TglTabMods";

            UILabel tabLabel = ModsTab.transform.GetChild(1).GetComponent<UILabel>();
            tabLabel.text = "Mods";
            // == Tab Construction == //

            // Template menu.
            Elements.Menu menu = new Elements.Menu("UIExpansionLibrary", Color.white, "UIExpansionLibrary Settings", Color.red);
            menu.AddLabel("UIExpansionLibrary <b>without</b> any compatible mods does nothing on its own.", Color.grey, true);
            menu.AddLabel("Configure the other mods within this menu, if you don't have any, install some!", Color.grey, true);

            InvokeOptionsLoaded(CurrentUIOptions);
        }

        internal static void ReportError(int ErrorCode, string ErrorInformation)
        {
            Main.BepLogger.LogError($"UIExpansionLibrary: ERROR ({ErrorCode}) - {ErrorInformation ?? "Undefined Error"}");
        }
    }

    public static class UIExpansionLibrary
    {

    }
}
