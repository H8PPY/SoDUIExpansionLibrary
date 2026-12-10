using JSGames.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace SoD_UIExpansionLibrary.Elements
{
    public class Dropdown
    {
        internal Transform self { get; set; }
        public Dropdown(Transform Menu, string Content, Action<int> OnValueChanged, List<string> DropdownOptions)
        {
            Transform DropdownHolder = Transform.Instantiate(UiAPI.TemplateDropdownValue, Menu);
            DropdownHolder.name = Content.RemoveWhitespace() + "DropdownValue";

            Text Label = DropdownHolder.Find("Label").GetComponent<Text>();
            Label.text = Content;

            UnityEngine.UI.Dropdown DropdownComponent = DropdownHolder.Find("Dropdown (Legacy)").GetComponent<UnityEngine.UI.Dropdown>();
            DropdownComponent.options = new List<UnityEngine.UI.Dropdown.OptionData>();
            DropdownComponent.AddOptions(DropdownOptions);
            DropdownComponent.RefreshShownValue();

            // Dropdown Fixes =============================================================================
            Transform TemplateHolder = DropdownComponent.transform.Find("Template");
            Canvas DropdownCanvas = TemplateHolder.GetComponent<Canvas>();
            if (DropdownCanvas == null) DropdownCanvas = TemplateHolder.gameObject.AddComponent<Canvas>();

            DropdownCanvas.overrideSorting = true;
            DropdownCanvas.sortingOrder = 3000;
            DropdownCanvas.planeDistance = 99;
            TemplateHolder.gameObject.layer = 29; // 2DNGUI

            if (TemplateHolder.GetComponent<GraphicRaycaster>() == null)
                TemplateHolder.gameObject.AddComponent<GraphicRaycaster>();
            // ============================================================================================

            DropdownComponent.onValueChanged.AddListener((i) => { OnValueChanged(i); });

            self = DropdownHolder;
            return;
        }
    }
}
