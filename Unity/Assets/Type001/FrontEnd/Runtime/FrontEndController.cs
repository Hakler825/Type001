using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace SinMage.Type001.FrontEnd
{
    [DisallowMultipleComponent, RequireComponent(typeof(UIDocument))]
    public sealed class FrontEndController : MonoBehaviour
    {
        [SerializeField] private AudioOutputController audioOutput;
        [SerializeField, Min(0.1f)] private float studioDuration = 2.2f;
        [SerializeField, Min(0.1f)] private float placeholderDuration = 1.2f;
        private readonly FrontEndFlow flow = new FrontEndFlow();
        private readonly List<VisualElement> focusOrder = new List<VisualElement>();
        private readonly Dictionary<Button, Action> actions = new Dictionary<Button, Action>();
        private VisualElement root;
        private VisualElement content;
        private Label help;
        private ScrollView optionsScroll;
        private Slider master;
        private Slider treble;
        private Slider bass;
        private Slider balance;
        private Label masterValue;
        private Label trebleValue;
        private Label bassValue;
        private Label balanceValue;
        private Button testButton;
        private float screenStarted;
        private Font runtimeFont;

        private void Start()
        {
            if (audioOutput == null) audioOutput = FindFirstObjectByType<AudioOutputController>();
            if (audioOutput == null)
            {
                Debug.LogError("Type001: use Type001 > Create or Open Startup Scene to configure the audio listener.", this);
                enabled = false;
                return;
            }
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            root = GetComponent<UIDocument>().rootVisualElement;
            root.Clear();
            root.AddToClassList("frontend");
            root.focusable = true;
            var styles = Resources.Load<StyleSheet>("Type001FrontEnd");
            if (styles != null) root.styleSheets.Add(styles);
            runtimeFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            root.style.unityFont = runtimeFont;
            root.RegisterCallback<KeyDownEvent>(KeyDown, TrickleDown.TrickleDown);
            // KeyDown handles WASD and arrows once; ignore default axis navigation.
            root.RegisterCallback<NavigationMoveEvent>(BlockDefaultNavigation, TrickleDown.TrickleDown);

            var header = new VisualElement();
            header.AddToClassList("header");
            header.Add(Text("SINMAGE STUDIOS", "studio-wordmark"));
            root.Add(header);
            content = new VisualElement();
            content.AddToClassList("content");
            root.Add(content);
            help = Text("", "help");
            root.Add(help);
            RenderScreen();
        }

        private void Update()
        {
            if (root == null) return;
            if (flow.IsTimedScreen)
            {
                float duration = flow.Screen == FrontEndScreen.Studio ? studioDuration : placeholderDuration;
                if (Time.unscaledTime - screenStarted >= duration) Advance();
            }
            if (flow.Screen == FrontEndScreen.Options && testButton != null)
                testButton.text = audioOutput.IsTesting ? "Stop audio test" : "Test audio: L / R / Both";
        }

        private static Label Text(string text, string className)
        {
            var label = new Label(text);
            label.AddToClassList(className);
            return label;
        }

        private Button AddButton(VisualElement parent, string text, Action action, string className = "menu-button")
        {
            var button = new Button(action) { text = text };
            button.AddToClassList(className);
            parent.Add(button);
            focusOrder.Add(button);
            actions.Add(button, action);
            return button;
        }

        private void RenderScreen()
        {
            content.Clear();
            focusOrder.Clear();
            actions.Clear();
            optionsScroll = null;
            testButton = null;
            screenStarted = Time.unscaledTime;
            var page = new VisualElement();
            page.AddToClassList("page");
            content.Add(page);

            switch (flow.Screen)
            {
                case FrontEndScreen.Studio:
                    var logo = Resources.Load<Texture2D>("Branding/SinMageStudios");
                    if (logo != null)
                    {
                        var image = new Image { image = logo, scaleMode = ScaleMode.ScaleToFit };
                        image.AddToClassList("studio-logo");
                        page.Add(image);
                    }
                    else page.Add(Text("SinMage Studios", "screen-title"));
                    AddButton(page, "Continue", Advance, "quiet-button");
                    help.text = "Enter / Space / Esc to skip";
                    break;
                case FrontEndScreen.LegalPlaceholder:
                    Placeholder(page, "Copyright & use", "To be added later", "Continue");
                    break;
                case FrontEndScreen.IntroPlaceholder:
                    Placeholder(page, "Opening cutscene", "To be added later", "Skip");
                    break;
                case FrontEndScreen.Title:
                    page.Add(Text("SINMAGE STUDIOS PRESENTS", "eyebrow"));
                    page.Add(Text("Type001", "title"));
                    page.Add(new VisualElement { name = "title-rule" });
                    AddButton(page, "Press Enter", Advance, "enter-button");
                    help.text = "Enter or click to continue";
                    break;
                case FrontEndScreen.MainMenu:
                    page.AddToClassList("menu-page");
                    page.Add(Text("Type001", "menu-title"));
                    page.Add(Text("MAIN MENU", "eyebrow"));
                    AddButton(page, "Options", OpenOptions);
                    var creation = new Button { text = "The Creation Command" };
                    creation.AddToClassList("menu-button");
                    creation.SetEnabled(false);
                    page.Add(creation);
                    page.Add(Text("The Creation Command — coming later", "muted"));
                    help.text = "W / S: navigate     Enter: select     Mouse: point & click";
                    break;
                case FrontEndScreen.Options:
                    BuildOptions(page);
                    break;
            }

            // A focused panel receives keyboard events even before a mouse click.
            root.schedule.Execute(() =>
            {
                if (focusOrder.Count > 0) focusOrder[0].Focus();
                else root.Focus();
            });
        }

        private void Placeholder(VisualElement page, string title, string message, string button)
        {
            page.Add(Text(title, "screen-title"));
            page.Add(Text(message, "placeholder"));
            AddButton(page, button, Advance, "quiet-button");
            help.text = "Enter / Space / Esc to skip";
        }

        private void BuildOptions(VisualElement page)
        {
            page.AddToClassList("options-page");
            page.Add(Text("Options", "screen-title"));
            page.Add(Text("AUDIO", "eyebrow"));
            optionsScroll = new ScrollView(ScrollViewMode.Vertical);
            optionsScroll.AddToClassList("options-scroll");
            page.Add(optionsScroll);
            AudioPreferences value = audioOutput.Preferences;
            master = AddSlider("Master", 0f, 1f, value.Master, out masterValue);
            treble = AddSlider("Treble", -12f, 12f, value.Treble, out trebleValue);
            bass = AddSlider("Bass", -12f, 12f, value.Bass, out bassValue);
            balance = AddSlider("Speaker balance   L / R", -1f, 1f, value.Balance, out balanceValue);
            foreach (Slider slider in new[] { master, treble, bass, balance })
                slider.RegisterValueChangedCallback(_ => ApplySliders());
            UpdateValueLabels();
            optionsScroll.Add(Text("Center = both speakers. Test audio plays left, right, then both.", "muted"));
            testButton = AddButton(optionsScroll, "Test audio: L / R / Both", audioOutput.ToggleSpeakerTest, "small-button");
            AddButton(optionsScroll, "Restore defaults", RestoreDefaults, "small-button");
            AddButton(optionsScroll, "Back", Back, "small-button");
            help.text = "W / S: navigate     A / D: adjust     Enter: select     Esc: back     Mouse: drag / click";
        }

        private Slider AddSlider(string label, float min, float max, float value, out Label readout)
        {
            var row = new VisualElement();
            row.AddToClassList("audio-row");
            var heading = new VisualElement();
            heading.AddToClassList("audio-heading");
            heading.Add(Text(label, "audio-label"));
            readout = Text("", "audio-value");
            heading.Add(readout);
            row.Add(heading);
            var slider = new Slider(min, max) { focusable = true };
            slider.SetValueWithoutNotify(value);
            slider.AddToClassList("audio-slider");
            row.Add(slider);
            optionsScroll.Add(row);
            focusOrder.Add(slider);
            return slider;
        }

        private void ApplySliders()
        {
            audioOutput.Apply(new AudioPreferences(master.value, treble.value, bass.value, balance.value));
            UpdateValueLabels();
        }

        private void UpdateValueLabels()
        {
            masterValue.text = Mathf.RoundToInt(master.value * 100f) + "%";
            trebleValue.text = treble.value.ToString("+0.0;-0.0;0.0") + " dB";
            bassValue.text = bass.value.ToString("+0.0;-0.0;0.0") + " dB";
            float offset = balance.value;
            balanceValue.text = Mathf.Abs(offset) < 0.005f ? "Center" :
                (offset < 0f ? "L " : "R ") + Mathf.RoundToInt(Mathf.Abs(offset) * 100f) + "%";
        }

        private void RestoreDefaults()
        {
            AudioPreferences value = AudioPreferences.Defaults;
            master.SetValueWithoutNotify(value.Master);
            treble.SetValueWithoutNotify(value.Treble);
            bass.SetValueWithoutNotify(value.Bass);
            balance.SetValueWithoutNotify(value.Balance);
            ApplySliders();
        }

        private void Advance() { if (flow.Advance()) RenderScreen(); }
        private void OpenOptions() { if (flow.OpenOptions()) RenderScreen(); }
        private void Back()
        {
            audioOutput.StopSpeakerTest();
            audioOutput.Save();
            if (flow.Back()) RenderScreen();
        }

        private void KeyDown(KeyDownEvent evt)
        {
            bool handled = true;
            bool accept = evt.keyCode == KeyCode.Return || evt.keyCode == KeyCode.KeypadEnter;
            if (flow.IsTimedScreen && (accept || evt.keyCode == KeyCode.Space || evt.keyCode == KeyCode.Escape))
                Advance();
            else if (flow.Screen == FrontEndScreen.Title && accept) Advance();
            else if (flow.Screen == FrontEndScreen.Options && evt.keyCode == KeyCode.Escape) Back();
            else if (evt.keyCode == KeyCode.W || evt.keyCode == KeyCode.UpArrow) MoveFocus(-1);
            else if (evt.keyCode == KeyCode.S || evt.keyCode == KeyCode.DownArrow) MoveFocus(1);
            else if (evt.keyCode == KeyCode.A || evt.keyCode == KeyCode.LeftArrow) AdjustSlider(-1);
            else if (evt.keyCode == KeyCode.D || evt.keyCode == KeyCode.RightArrow) AdjustSlider(1);
            else if (accept || evt.keyCode == KeyCode.Space)
            {
                if (FocusedControl() is Button button && actions.TryGetValue(button, out Action action)) action();
            }
            else handled = false;
            if (handled) evt.StopImmediatePropagation();
        }

        private VisualElement FocusedControl()
        {
            var focused = root.focusController?.focusedElement as VisualElement;
            while (focused != null)
            {
                if (focusOrder.Contains(focused)) return focused;
                focused = focused.parent;
            }
            return null;
        }

        private void MoveFocus(int direction)
        {
            if (focusOrder.Count == 0) return;
            int index = focusOrder.IndexOf(FocusedControl());
            index = index < 0 ? 0 : (index + direction + focusOrder.Count) % focusOrder.Count;
            focusOrder[index].Focus();
            if (optionsScroll != null) optionsScroll.ScrollTo(focusOrder[index]);
        }

        private void AdjustSlider(int direction)
        {
            if (!(FocusedControl() is Slider slider)) return;
            float step = slider == treble || slider == bass ? 0.5f : 0.05f;
            slider.value = Mathf.Clamp(slider.value + direction * step, slider.lowValue, slider.highValue);
        }

        private static void BlockDefaultNavigation(NavigationMoveEvent evt) => evt.StopImmediatePropagation();

        private void OnDestroy()
        {
            if (root != null)
            {
                root.UnregisterCallback<KeyDownEvent>(KeyDown, TrickleDown.TrickleDown);
                root.UnregisterCallback<NavigationMoveEvent>(BlockDefaultNavigation, TrickleDown.TrickleDown);
            }
            if (audioOutput != null) { audioOutput.StopSpeakerTest(); audioOutput.Save(); }
        }
    }
}
