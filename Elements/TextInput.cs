using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace SoD_UIExpansionLibrary.Elements
{
    public class TextInput
    {
        internal Transform self { get; set; }
        public TextInput(Transform Menu, string Content, Action<string> OnValueChanged, int CharacterLimit = 0, string PlaceholderText = null, string DefaultText = null)
        {
            Transform TextInputHolder = Transform.Instantiate(UiAPI.TemplateInputValue, Menu);
            TextInputHolder.name = Content.RemoveWhitespace() + "InputValue";

            Text Label = TextInputHolder.Find("Label").GetComponent<Text>();
            Label.text = Content;

            InputField TextInputField = TextInputHolder.Find("InputField (Legacy)").GetComponent<InputField>();
            string CharacterLimitText = CharacterLimit > 0 ? $"({CharacterLimit} Character(s))" : string.Empty;
            TextInputField.placeholder.GetComponent<Text>().text = $"{PlaceholderText ?? "Enter Text..."} {CharacterLimitText}";
            TextInputField.onValueChanged.AddListener((s) => { OnValueChanged.Invoke(s); });
            TextInputField.characterLimit = CharacterLimit;

            self = TextInputHolder;
            return;
        }
    }
}
