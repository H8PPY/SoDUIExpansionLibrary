using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace SoD_UIExpansionLibrary.Elements
{
    public class Label
    {
        public Transform self { get; internal set; }
        public Text Text { get; internal set; }
        public Label(Transform Menu, string Content, Color TextColor = default, bool RichText = true)
        {
            if (TextColor == default) TextColor = Color.white;
            Transform Label = Transform.Instantiate(UiAPI.TemplateTextLabel, Menu);
            Label.name = Content.RemoveWhitespace() + "Label";

            Text LabelText = Label.GetComponent<Text>();
            LabelText.color = TextColor;
            LabelText.text = Content;
            LabelText.supportRichText = RichText;

            self = Label;
            Text = LabelText;
            return;
        }
    }
}
