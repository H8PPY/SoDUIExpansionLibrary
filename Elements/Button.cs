using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace SoD_UIExpansionLibrary.Elements
{
    public class Button
    {
        internal Transform self { get; set; }
        public Button(Transform Menu, string Content, Action OnClick)
        {
            Transform Button = Transform.Instantiate(UiAPI.TemplateButtonInvoke, Menu);
            Button.name = Content.RemoveWhitespace() + "ButtonInvoke";

            UnityEngine.UI.Button ButtonComponent = Button.GetComponent<UnityEngine.UI.Button>();
            ButtonComponent.onClick.AddListener(() => { OnClick.Invoke(); });

            self = Button;
            return;
        }
    }
}
