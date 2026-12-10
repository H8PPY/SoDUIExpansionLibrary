using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace SoD_UIExpansionLibrary.Elements
{
    public class Menu
    {
        internal Transform self { get; set; }
        /// <summary>
        /// Initializes a menu with title and expandable settings sections. You can add your elements using .Add[Element]() (ex. AddButton())
        /// </summary>
        /// <param name="Name">The menu name.</param>
        /// <param name="TitleColor">The title text color.</param>
        /// <param name="ExpanderText">The expander label text.</param>
        /// <param name="ExpanderColor">The expander background color.</param>
        public Menu(string Name, Color TitleColor = default, string ExpanderText = null, Color ExpanderColor = default)
        {
            // I will allow for duplicate menus, only for now.
            //if (UiAPI.CreatedMenus.Any((a) => Name == a.Item1)) return;
            if (TitleColor == default) TitleColor = Color.white;
            if (ExpanderColor == default) TitleColor = Color.white;

            // == TitleLabel ==
            Transform TitleLabel = Transform.Instantiate(UiAPI.TemplateTitleLabel, UiAPI.ScrollViewContent);
            TitleLabel.name = Name.RemoveWhitespace() + "TitleLabel";

            Text TitleLabelText = TitleLabel.GetComponent<Text>();
            TitleLabelText.color = TitleColor;
            TitleLabelText.text = Name;

            // == SettingExpander ==
            Transform ModSettingExpander = Transform.Instantiate(UiAPI.TemplateSettingExpander, UiAPI.ScrollViewContent);
            ModSettingExpander.name = Name.RemoveWhitespace() + "TitleLabel";

            Image SettingExpanderImage = ModSettingExpander.GetComponent<Image>();
            SettingExpanderImage.color = ExpanderColor;

            Text SettingExpanderText = ModSettingExpander.Find("Label").GetComponent<Text>();
            SettingExpanderText.text = ExpanderText ?? $"{Name} (Main Settings)";
            SettingExpanderText.color = TitleColor;

            // == SettingHolder ==
            Transform ModSettingHolder = Transform.Instantiate(UiAPI.TemplateSettingHolder, UiAPI.ScrollViewContent);
            ModSettingHolder.name = Name.RemoveWhitespace() + "SettingHolder";
            ModSettingHolder.DestroyChildren(); // Thank you SoD for having this extension.

            UnityEngine.UI.Toggle SettingExpanderToggle = ModSettingExpander.GetComponent<UnityEngine.UI.Toggle>();
            SettingExpanderToggle.onValueChanged.AddListener((b) => { ModSettingHolder.gameObject.SetActive(b); });

            TitleLabel.gameObject.SetActive(true);
            ModSettingExpander.gameObject.SetActive(true);
            ModSettingHolder.gameObject.SetActive(true);

            self = ModSettingHolder;
            return;
        }

        #region Element Functions
        // Every single one of these summaries was basically generated using Co-Pilot.
        // I can't be bothered trying to cohesively write out every summary for those elements.

        /// <summary>
        /// Adds a button into the menu.
        /// </summary>
        /// <param name="Content">The text displayed on the button.</param>
        /// <param name="OnClick">The action to invoke when the button is clicked.</param>
        /// <returns>The newly created button.</returns>
        public Button AddButton(string Content, Action OnClick) 
            => new Button(self, Content, OnClick);
        /// <summary>
        /// Adds a toggle with the specified content and initial state.
        /// </summary>
        /// <param name="Content">The text displayed by the toggle.</param>
        /// <param name="OnValueChanged">The action invoked when the toggle state changes.</param>
        /// <param name="DefaultState">The initial state of the toggle.</param>
        /// <returns>The newly created toggle.</returns>
        public Toggle AddToggle(string Content, Action<bool> OnValueChanged, bool DefaultState = false) 
            => new Toggle(self, Content, OnValueChanged, DefaultState);
        /// <summary>
        /// Adds a slider control to the menu.
        /// </summary>
        /// <param name="Content">The text displayed by the slider.</param>
        /// <param name="OnValueChanged">The action invoked when the slider value changes.</param>
        /// <param name="MinValue">The minimum value allowed by the slider.</param>
        /// <param name="MaxValue">The maximum value allowed by the slider.</param>
        /// <param name="CurrentValue">The initial value of the slider.</param>
        /// <param name="WholeNumbers">Whether the slider accepts whole-number values only.</param>
        /// <returns>The newly created slider.</returns>
        public Slider AddSlider(string Content, Action<float> OnValueChanged, float MinValue, float MaxValue, float CurrentValue = 0.352f, bool WholeNumbers = false)
            => new Slider(self, Content, OnValueChanged, MinValue, MaxValue, CurrentValue, WholeNumbers);
        /// <summary>
        /// Creates a label with or without text formatting.
        /// </summary>
        /// <param name="Content">The text displayed by the label.</param>
        /// <param name="TextColor">The color of the label text.</param>
        /// <param name="RichText"><see langword="true"/> to enable rich text formatting; otherwise, <see langword="false"/>.</param>
        /// <returns>The newly created <see cref="Label"/>.</returns>
        public Label AddLabel(string Content, Color TextColor = default, bool RichText = true)
            => new Label(self, Content, TextColor, RichText);
        /// <summary>
        /// Creates a text input with the specified content and configuration.
        /// </summary>
        /// <param name="Content">The content or label of the text input.</param>
        /// <param name="OnValueChanged">The action to invoke when the text value changes.</param>
        /// <param name="CharacterLimit">The maximum number of characters allowed. A value of 0 specifies no limit.</param>
        /// <param name="PlaceholderText">The text displayed when the input is empty.</param>
        /// <param name="DefaultText">The initial text of the input.</param>
        /// <returns>The newly created text input.</returns>
        public TextInput AddTextInput(string Content, Action<string> OnValueChanged, int CharacterLimit = 0, string PlaceholderText = null, string DefaultText = null)
            => new TextInput(self, Content, OnValueChanged, CharacterLimit, PlaceholderText, DefaultText);
        /// <summary>
        /// Creates a dropdown element.
        /// </summary>
        /// <param name="Content">The text displayed for the dropdown.</param>
        /// <param name="OnValueChanged">The action invoked when the selected option changes.</param>
        /// <param name="DropdownOptions">The available dropdown options.</param>
        /// <returns>The newly created dropdown.</returns>
        public Dropdown AddDropdown(string Content, Action<int> OnValueChanged, List<string> DropdownOptions)
            => new Dropdown(self, Content, OnValueChanged, DropdownOptions);
        #endregion
    }
}
