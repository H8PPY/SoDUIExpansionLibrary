# SoD-UIExpansionLibrary
UIExpansionLibrary is a BepInEx plugin which allows you to add elements and menus into SoD's settings menu.

## Integration

Integrating UIExpansionLibrary into your mod is decently simple, and only requires a few things to get into menu creation.
> [!NOTE]
> For certain cases where UIExpansionLibrary does not seem to add your menus, check your Harmony patches! Failed harmony patches may cause the mod not to subscribe to the OptionsLoaded event!
> 
> If you are a complete beginner to modding, you should probably get started with the basics before trying to use this library.

Before starting, you'll need to add UIExpansionLibrary as a reference inside of your mods `.csproj`. You can figure out how to do that here: https://learn.microsoft.com/en-us/visualstudio/ide/how-to-add-or-remove-references-by-using-the-reference-manager?view=visualstudio

First, you'll need to add the BepInDependency attribute onto your mods class (one which inherits the BepInEx.BaseUnityPlugin type). Do it like so:
```cs
    [BepInPlugin("com.user.MyFirstSODMod", "MyFirstSODMod", "1.0.0")]
    [BepInDependency("com.H8PPY.SoDUIExpansionLibrary", BepInDependency.DependencyFlags.SoftDependency)]
    public class Main : BaseUnityPlugin
    {
      ... 
```
Make sure you make it a "SoftDependency", and not the default "HardDependency". Users without the mod may not be able to use your mod because of it!

Next, within your Awake() function. Add something like this:

```cs
if (Chainloader.PluginInfos.ContainsKey("com.H8PPY.SoDUIExpansionLibrary"))
{
    BepLogger.LogInfo("MyFirstSODMod: Hooking UIExpansionLibrary menu.");
    SoD_UIExpansionLibrary.UiAPI.OptionsLoaded += OnOptionsLoaded; // Make sure to include the assembly!
}
```
With that, you can now work on your menu. You can use this template below as a starting point to see what available elements you have:
```cs
private void OnOptionsLoaded(UiOptions UiOptionInstance)
{
    Logger.LogInfo("MyFirstSODMod: OptionsLoaded callback invoked!");

    SoD_UIExpansionLibrary.Elements.Menu UITweaksMenu =
        new SoD_UIExpansionLibrary.Elements.Menu(
            "MyFirstSODMod",
            ExpanderColor: Color.blue // Make this whatever color you please!
        );

    UITweaksMenu.AddButton("Test Button", () => { }); // Action
    UITweaksMenu.AddToggle("How are you?", (b) => { }, false); // Action<bool>
    UITweaksMenu.AddSlider("Slider Thing", (f) => { }, 0.1f, 2f, 1f, false); // Action<float>
    UITweaksMenu.AddTextInput("Label Text", (s) => { }, 128); // Action<string>
    UITweaksMenu.AddLabel(LabelText, Color.white, true);
    UITweaksMenu.AddDropdown(
        "Drop",
        (i) => { }, // Action<int>
        new List<string>() { "Hi", "Byte", "Bye" }
    );
}
```
You can hover over these add methods to get insight on what they do, you can look at the source for more insight on how they function. 

With UIExpansionLibrary, you get the following 6 elements to use within your mod: Toggles, Buttons, Sliders, TextInputs, Dropdowns, and Labels. This is usually enough for basically every mod, but if you need more for some reason, you can add your own!
> [!NOTE]
> With creating your own, you'll probably need to either add extension methods for the Menu class, or initialize them like this:
> ```cs
> CustomElements.MyCustomElement customElement = new CustomElements.MyCustomElement(Menu, "MyCustomElement", /*Whatever variables you made*/);
> ```

