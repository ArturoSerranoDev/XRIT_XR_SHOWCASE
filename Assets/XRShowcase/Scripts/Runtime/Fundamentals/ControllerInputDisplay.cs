using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace XRShowcase
{
    /// <summary>
    /// Creates Input System actions bound to every common XR controller control (by usage, so it works with
    /// any OpenXR interaction profile) and displays their values as bars/indicators on a canvas.
    /// </summary>
    public class ControllerInputDisplay : MonoBehaviour
    {
        public RectTransform leftColumn;
        public RectTransform rightColumn;

        class Row
        {
            public InputAction action;
            public Image fill;
            public TMP_Text value;
            public bool isVector;
        }

        static readonly (string label, string usage, bool vector)[] k_Controls =
        {
            ("Trigger", "{Trigger}", false),
            ("Grip", "{Grip}", false),
            ("Thumbstick", "{Primary2DAxis}", true),
            ("Thumbstick Click", "{Primary2DAxisClick}", false),
            ("Thumbstick Touch", "{Primary2DAxisTouch}", false),
            ("Primary (A/X)", "{PrimaryButton}", false),
            ("Secondary (B/Y)", "{SecondaryButton}", false),
            ("Menu", "{MenuButton}", false),
            ("Trigger Touch", "{TriggerTouch}", false),
        };

        readonly List<Row> m_Rows = new();

        void Start()
        {
            Build(leftColumn, "LeftHand");
            Build(rightColumn, "RightHand");
        }

        void Build(RectTransform column, string hand)
        {
            if (column == null)
                return;
            UIFactory.CreateText(column, hand == "LeftHand" ? "LEFT CONTROLLER" : "RIGHT CONTROLLER", 34f, UIFactory.AccentColor, TextAlignmentOptions.Center, FontStyles.Bold, 50f);
            foreach (var (label, usage, vector) in k_Controls)
            {
                var action = new InputAction($"{hand} {label}", vector ? InputActionType.Value : InputActionType.PassThrough,
                    $"<XRController>{{{hand}}}/{usage}", expectedControlType: vector ? "Vector2" : null);
                action.Enable();

                var row = UIFactory.CreateHorizontalGroup(column, 48f, 10f);
                var name = UIFactory.CreateText(row, label, 24f, UIFactory.TextColor, TextAlignmentOptions.MidlineLeft);
                name.gameObject.AddComponent<LayoutElement>().preferredWidth = 230f;

                var barBg = new GameObject("Bar", typeof(RectTransform));
                barBg.layer = column.gameObject.layer;
                barBg.transform.SetParent(row, false);
                barBg.AddComponent<Image>().color = new Color(0.2f, 0.22f, 0.28f);
                barBg.AddComponent<LayoutElement>().preferredWidth = 200f;
                var fillGo = new GameObject("Fill", typeof(RectTransform));
                fillGo.layer = column.gameObject.layer;
                fillGo.transform.SetParent(barBg.transform, false);
                var fill = fillGo.AddComponent<Image>();
                fill.color = UIFactory.AccentColor;
                var frt = (RectTransform)fillGo.transform;
                frt.anchorMin = Vector2.zero;
                frt.anchorMax = new Vector2(0f, 1f);
                frt.offsetMin = frt.offsetMax = Vector2.zero;

                var value = UIFactory.CreateText(row, "-", 22f, UIFactory.MutedTextColor, TextAlignmentOptions.MidlineRight);
                value.gameObject.AddComponent<LayoutElement>().preferredWidth = 120f;
                m_Rows.Add(new Row { action = action, fill = fill, value = value, isVector = vector });
            }
        }

        void Update()
        {
            foreach (var row in m_Rows)
            {
                float amount;
                if (row.isVector)
                {
                    var v = row.action.ReadValue<Vector2>();
                    amount = Mathf.Clamp01(v.magnitude);
                    row.value.text = $"{v.x:0.0},{v.y:0.0}";
                }
                else
                {
                    var control = row.action.activeControl;
                    amount = control != null ? Mathf.Clamp01(System.Convert.ToSingle(control.ReadValueAsObject())) : 0f;
                    row.value.text = amount.ToString("0.00");
                }

                var rt = (RectTransform)row.fill.transform;
                rt.anchorMax = new Vector2(amount, 1f);
                row.fill.color = amount > 0.5f ? new Color(0.3f, 1f, 0.45f) : UIFactory.AccentColor;
            }
        }

        void OnDestroy()
        {
            foreach (var row in m_Rows)
                row.action.Dispose();
        }
    }
}
