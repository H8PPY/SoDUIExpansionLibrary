using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace SoD_UIExpansionLibrary.Elements
{
    public class Slider
    {
        internal Transform self { get; set; }
        public Slider(Transform Menu, string Content, Action<float> OnValueChanged, float MinValue, float MaxValue, float CurrentValue = 0.352f, bool WholeNumbers = false)
        {
            Transform SliderHolder = Transform.Instantiate(UiAPI.TemplateSliderModifier, Menu);
            SliderHolder.name = Content.RemoveWhitespace() + "SliderModifier";

            Text SliderTextContent = SliderHolder.Find("Label").GetComponent<Text>();
            SliderTextContent.text = Content;

            Text ValueText = SliderHolder.Find("Value").GetComponent<Text>();
            ValueText.text = Math.Round(CurrentValue, 3).ToString();
            UnityEngine.UI.Slider SliderComponent = SliderHolder.Find("Slider").GetComponent<UnityEngine.UI.Slider>();
            SliderComponent.onValueChanged.AddListener((f) =>
            {
                f = (float)Math.Round(f, 3); // Force round it to 3 decimal places.
                ValueText.text = f.ToString();
                OnValueChanged.Invoke(f);
            });

            SliderComponent.wholeNumbers = WholeNumbers;
            SliderComponent.minValue = MinValue;
            SliderComponent.maxValue = MaxValue;

            self = SliderHolder;
            return;
        }
    }
}
