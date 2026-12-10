using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace SoD_UIExpansionLibrary.Elements
{
    public class Toggle
    {
        internal Transform self { get; set; }
        public Toggle(Transform Menu, string Content, Action<bool> OnValueChanged, bool DefaultState = false)
        {
            Transform ToggleValue = Transform.Instantiate(UiAPI.TemplateToggleValue, Menu);
            ToggleValue.name = Content.RemoveWhitespace() + "ToggleValue";

            Text Label = ToggleValue.Find("Label").GetComponent<Text>();
            Label.text = Content;

            UnityEngine.UI.Toggle ToggleComponent = ToggleValue.GetComponent<UnityEngine.UI.Toggle>();
            ToggleComponent.isOn = DefaultState;
            ToggleComponent.onValueChanged.AddListener((b) => { OnValueChanged.Invoke(b); });

            self = ToggleValue;
            return;
        }
    }
}
