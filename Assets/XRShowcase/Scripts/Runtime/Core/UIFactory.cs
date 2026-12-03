using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.UI;

namespace XRShowcase
{
    /// <summary>
    /// Small code-only uGUI/TextMeshPro factory. Used both at edit time (scene builder) and at runtime
    /// (hub menu) so every panel in the showcase shares the same look.
    /// </summary>
    public static class UIFactory
    {
        public static readonly Color PanelColor = new(0.08f, 0.09f, 0.12f, 0.92f);
        public static readonly Color ButtonColor = new(0.18f, 0.22f, 0.32f, 1f);
        public static readonly Color AccentColor = new(0.25f, 0.65f, 1f, 1f);
        public static readonly Color TextColor = new(0.95f, 0.96f, 1f, 1f);
        public static readonly Color MutedTextColor = new(0.7f, 0.75f, 0.85f, 1f);

        /// <summary>Default world scale: 1 canvas pixel = 1 mm.</summary>
        public const float MetersPerPixel = 0.001f;

        public static Canvas CreateWorldCanvas(string name, Transform parent, Vector3 position, Quaternion rotation, Vector2 sizePx, bool background = true)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = LayerMask.NameToLayer("UI");
            if (parent != null)
                go.transform.SetParent(parent, false);
            go.transform.SetPositionAndRotation(position, rotation);
            go.transform.localScale = Vector3.one * MetersPerPixel;

            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.dynamicPixelsPerUnit = 3f;
            go.AddComponent<TrackedDeviceGraphicRaycaster>();

            var rt = (RectTransform)go.transform;
            rt.sizeDelta = sizePx;

            if (background)
            {
                var img = go.AddComponent<Image>();
                img.color = PanelColor;
            }

            return canvas;
        }

        public static RectTransform CreateVerticalGroup(Transform parent, float spacing = 12f, int padding = 24, TextAnchor alignment = TextAnchor.UpperCenter)
        {
            var go = new GameObject("Vertical Group", typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            Stretch(rt);
            var layout = go.AddComponent<VerticalLayoutGroup>();
            layout.spacing = spacing;
            layout.padding = new RectOffset(padding, padding, padding, padding);
            layout.childAlignment = alignment;
            layout.childControlHeight = true;
            layout.childControlWidth = true;
            layout.childForceExpandHeight = false;
            layout.childForceExpandWidth = true;
            return rt;
        }

        public static RectTransform CreateHorizontalGroup(Transform parent, float height, float spacing = 12f)
        {
            var go = new GameObject("Horizontal Group", typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            go.transform.SetParent(parent, false);
            var layout = go.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = spacing;
            layout.childControlHeight = true;
            layout.childControlWidth = true;
            layout.childForceExpandHeight = true;
            layout.childForceExpandWidth = true;
            var le = go.AddComponent<LayoutElement>();
            le.preferredHeight = height;
            le.minHeight = height;
            return (RectTransform)go.transform;
        }

        public static TextMeshProUGUI CreateText(Transform parent, string text, float fontSize, Color? color = null,
            TextAlignmentOptions alignment = TextAlignmentOptions.TopLeft, FontStyles style = FontStyles.Normal, float preferredHeight = -1f)
        {
            var go = new GameObject("Text", typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            go.transform.SetParent(parent, false);
            var tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.color = color ?? TextColor;
            tmp.alignment = alignment;
            tmp.fontStyle = style;
            tmp.textWrappingMode = TextWrappingModes.Normal;
            tmp.raycastTarget = false;
            if (preferredHeight > 0f)
            {
                var le = go.AddComponent<LayoutElement>();
                le.preferredHeight = preferredHeight;
            }

            return tmp;
        }

        public static Button CreateButton(Transform parent, string label, float height = 70f, Color? color = null, UnityAction onClick = null, float fontSize = 30f)
        {
            var go = new GameObject($"Button - {label}", typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.color = color ?? ButtonColor;
            var button = go.AddComponent<Button>();
            var colors = button.colors;
            colors.highlightedColor = new Color(1.25f, 1.25f, 1.25f, 1f);
            colors.pressedColor = new Color(0.7f, 0.85f, 1.2f, 1f);
            colors.selectedColor = Color.white;
            button.colors = colors;
            var le = go.AddComponent<LayoutElement>();
            le.preferredHeight = height;
            le.minHeight = height;

            var text = CreateText(go.transform, label, fontSize, TextColor, TextAlignmentOptions.Center, FontStyles.Bold);
            Stretch((RectTransform)text.transform, 8f);

            if (onClick != null)
                button.onClick.AddListener(onClick);
            return button;
        }

        public static Toggle CreateToggle(Transform parent, string label, bool isOn, float height = 60f)
        {
            var go = new GameObject($"Toggle - {label}", typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            go.transform.SetParent(parent, false);
            var le = go.AddComponent<LayoutElement>();
            le.preferredHeight = height;
            le.minHeight = height;

            var bgGo = new GameObject("Background", typeof(RectTransform));
            bgGo.layer = go.layer;
            bgGo.transform.SetParent(go.transform, false);
            var bgRt = (RectTransform)bgGo.transform;
            bgRt.anchorMin = new Vector2(0f, 0.5f);
            bgRt.anchorMax = new Vector2(0f, 0.5f);
            bgRt.pivot = new Vector2(0f, 0.5f);
            bgRt.sizeDelta = new Vector2(height * 0.8f, height * 0.8f);
            var bg = bgGo.AddComponent<Image>();
            bg.color = ButtonColor;

            var checkGo = new GameObject("Checkmark", typeof(RectTransform));
            checkGo.layer = go.layer;
            checkGo.transform.SetParent(bgGo.transform, false);
            Stretch((RectTransform)checkGo.transform, 10f);
            var check = checkGo.AddComponent<Image>();
            check.color = AccentColor;

            var toggle = go.AddComponent<Toggle>();
            toggle.targetGraphic = bg;
            toggle.graphic = check;
            toggle.isOn = isOn;

            var text = CreateText(go.transform, label, 28f, TextColor, TextAlignmentOptions.MidlineLeft);
            var trt = (RectTransform)text.transform;
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.offsetMin = new Vector2(height, 0f);
            trt.offsetMax = Vector2.zero;
            return toggle;
        }

        public static Slider CreateSlider(Transform parent, string label, float min, float max, float value, bool wholeNumbers = false, float height = 80f)
        {
            var root = new GameObject($"Slider - {label}", typeof(RectTransform));
            root.layer = parent.gameObject.layer;
            root.transform.SetParent(parent, false);
            var le = root.AddComponent<LayoutElement>();
            le.preferredHeight = height;
            le.minHeight = height;

            var text = CreateText(root.transform, label, 24f, MutedTextColor, TextAlignmentOptions.TopLeft);
            var trt = (RectTransform)text.transform;
            trt.anchorMin = new Vector2(0f, 0.55f);
            trt.anchorMax = Vector2.one;
            trt.offsetMin = trt.offsetMax = Vector2.zero;

            var sliderGo = new GameObject("Slider", typeof(RectTransform));
            sliderGo.layer = root.layer;
            sliderGo.transform.SetParent(root.transform, false);
            var srt = (RectTransform)sliderGo.transform;
            srt.anchorMin = new Vector2(0f, 0f);
            srt.anchorMax = new Vector2(1f, 0.5f);
            srt.offsetMin = new Vector2(10f, 4f);
            srt.offsetMax = new Vector2(-10f, -4f);

            var bg = NewImage("Background", sliderGo.transform, new Color(0.2f, 0.22f, 0.28f, 1f));
            var bgRt = (RectTransform)bg.transform;
            bgRt.anchorMin = new Vector2(0f, 0.35f);
            bgRt.anchorMax = new Vector2(1f, 0.65f);
            bgRt.offsetMin = bgRt.offsetMax = Vector2.zero;

            var fillArea = new GameObject("Fill Area", typeof(RectTransform));
            fillArea.layer = root.layer;
            fillArea.transform.SetParent(sliderGo.transform, false);
            var faRt = (RectTransform)fillArea.transform;
            faRt.anchorMin = new Vector2(0f, 0.35f);
            faRt.anchorMax = new Vector2(1f, 0.65f);
            faRt.offsetMin = faRt.offsetMax = Vector2.zero;
            var fill = NewImage("Fill", fillArea.transform, AccentColor);
            var fRt = (RectTransform)fill.transform;
            fRt.sizeDelta = Vector2.zero;

            var handleArea = new GameObject("Handle Slide Area", typeof(RectTransform));
            handleArea.layer = root.layer;
            handleArea.transform.SetParent(sliderGo.transform, false);
            var haRt = (RectTransform)handleArea.transform;
            Stretch(haRt);
            var handle = NewImage("Handle", handleArea.transform, Color.white);
            var hRt = (RectTransform)handle.transform;
            hRt.sizeDelta = new Vector2(28f, 0f);

            var slider = sliderGo.AddComponent<Slider>();
            slider.fillRect = fRt;
            slider.handleRect = hRt;
            slider.targetGraphic = handle;
            slider.direction = Slider.Direction.LeftToRight;
            slider.minValue = min;
            slider.maxValue = max;
            slider.wholeNumbers = wholeNumbers;
            slider.value = value;
            return slider;
        }

        public static TMP_Dropdown CreateDropdown(Transform parent, string[] options, float height = 70f)
        {
            var resources = new TMP_DefaultControls.Resources();
            var go = TMP_DefaultControls.CreateDropdown(resources);
            go.transform.SetParent(parent, false);
            SetLayerRecursively(go, parent.gameObject.layer);
            var le = go.AddComponent<LayoutElement>();
            le.preferredHeight = height;
            le.minHeight = height;
            var dd = go.GetComponent<TMP_Dropdown>();
            dd.ClearOptions();
            dd.AddOptions(new System.Collections.Generic.List<string>(options));
            if (dd.captionText != null)
                dd.captionText.fontSize = 28f;
            if (dd.itemText != null)
                dd.itemText.fontSize = 26f;
            var template = dd.template;
            if (template != null)
                template.sizeDelta = new Vector2(template.sizeDelta.x, 260f);
            return dd;
        }

        public static TMP_InputField CreateInputField(Transform parent, string placeholder, float height = 70f)
        {
            var resources = new TMP_DefaultControls.Resources();
            var go = TMP_DefaultControls.CreateInputField(resources);
            go.transform.SetParent(parent, false);
            SetLayerRecursively(go, parent.gameObject.layer);
            var le = go.AddComponent<LayoutElement>();
            le.preferredHeight = height;
            le.minHeight = height;
            var input = go.GetComponent<TMP_InputField>();
            if (input.placeholder is TMP_Text ph)
            {
                ph.text = placeholder;
                ph.fontSize = 28f;
            }

            if (input.textComponent != null)
                input.textComponent.fontSize = 28f;
            return input;
        }

        /// <summary>A 3D (non-canvas) text label, useful for floating captions next to exhibits.</summary>
        public static TextMeshPro CreateLabel3D(Transform parent, Vector3 worldPosition, string text, float fontSize = 1.2f, Color? color = null, bool billboard = false)
        {
            var go = new GameObject($"Label - {text.Split('\n')[0]}");
            if (parent != null)
                go.transform.SetParent(parent, false);
            go.transform.position = worldPosition;
            var tmp = go.AddComponent<TextMeshPro>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.color = color ?? TextColor;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.textWrappingMode = TextWrappingModes.Normal;
            tmp.rectTransform.sizeDelta = new Vector2(1.2f, 0.4f);
            if (billboard)
                go.AddComponent<FaceCamera>();
            return tmp;
        }

        public static void Stretch(RectTransform rt, float inset = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(inset, inset);
            rt.offsetMax = new Vector2(-inset, -inset);
        }

        static Image NewImage(string name, Transform parent, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.color = color;
            return img;
        }

        static void SetLayerRecursively(GameObject go, int layer)
        {
            go.layer = layer;
            foreach (Transform child in go.transform)
                SetLayerRecursively(child.gameObject, layer);
        }
    }
}
