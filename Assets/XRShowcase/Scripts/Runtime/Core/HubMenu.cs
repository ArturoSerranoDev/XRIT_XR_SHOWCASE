using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace XRShowcase
{
    /// <summary>
    /// Builds the hub scene menu at runtime from <see cref="ShowcaseCatalog"/>:
    /// one column per category, one button per scene and a details panel that updates on hover.
    /// </summary>
    [RequireComponent(typeof(Canvas))]
    public class HubMenu : MonoBehaviour
    {
        static readonly Dictionary<ShowcaseCategory, Color> k_CategoryColors = new()
        {
            { ShowcaseCategory.Fundamentals, new Color(0.20f, 0.45f, 0.75f) },
            { ShowcaseCategory.Interaction, new Color(0.20f, 0.55f, 0.45f) },
            { ShowcaseCategory.UI, new Color(0.55f, 0.40f, 0.70f) },
            { ShowcaseCategory.Locomotion, new Color(0.75f, 0.50f, 0.20f) },
            { ShowcaseCategory.Hands, new Color(0.70f, 0.35f, 0.45f) },
            { ShowcaseCategory.MixedReality, new Color(0.20f, 0.60f, 0.70f) },
            { ShowcaseCategory.Platform, new Color(0.45f, 0.45f, 0.50f) },
            { ShowcaseCategory.Creative, new Color(0.80f, 0.35f, 0.25f) },
        };

        TextMeshProUGUI m_DetailTitle;
        TextMeshProUGUI m_DetailBody;

        void Start() => Build();

        void Build()
        {
            var root = (RectTransform)transform;
            var outer = UIFactory.CreateVerticalGroup(root, 18f, 30);

            UIFactory.CreateText(outer, "XR Interaction Toolkit Showcase", 64f, UIFactory.TextColor, TextAlignmentOptions.Center, FontStyles.Bold, 80f);
            UIFactory.CreateText(outer, "XRI 3 | XR Hands | AR Foundation | OpenXR Meta | Composition Layers  -  from the basics to creative mash-ups",
                28f, UIFactory.MutedTextColor, TextAlignmentOptions.Center, FontStyles.Italic, 40f);

            var grid = new GameObject("Category Grid", typeof(RectTransform));
            grid.layer = gameObject.layer;
            grid.transform.SetParent(outer, false);
            var gridLayout = grid.AddComponent<GridLayoutGroup>();
            gridLayout.cellSize = new Vector2(640f, 560f);
            gridLayout.spacing = new Vector2(20f, 20f);
            gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            gridLayout.constraintCount = 4;
            gridLayout.childAlignment = TextAnchor.UpperCenter;
            var gridLe = grid.AddComponent<LayoutElement>();
            gridLe.preferredHeight = 1140f;

            foreach (ShowcaseCategory category in System.Enum.GetValues(typeof(ShowcaseCategory)))
            {
                if (category == ShowcaseCategory.Hub)
                    continue;
                BuildCategory(grid.transform, category);
            }

            var details = new GameObject("Details", typeof(RectTransform));
            details.layer = gameObject.layer;
            details.transform.SetParent(outer, false);
            details.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.35f);
            var dle = details.AddComponent<LayoutElement>();
            dle.preferredHeight = 190f;
            var dGroup = UIFactory.CreateVerticalGroup(details.transform, 6f, 16, TextAnchor.UpperLeft);
            m_DetailTitle = UIFactory.CreateText(dGroup, "Hover a scene to see what it shows", 36f, UIFactory.AccentColor, TextAlignmentOptions.TopLeft, FontStyles.Bold, 46f);
            m_DetailBody = UIFactory.CreateText(dGroup, ShowcaseCatalog.Entries[0].tryThis, 26f, UIFactory.TextColor, TextAlignmentOptions.TopLeft, FontStyles.Normal, 110f);
        }

        void BuildCategory(Transform parent, ShowcaseCategory category)
        {
            var color = k_CategoryColors.TryGetValue(category, out var c) ? c : UIFactory.ButtonColor;

            var panel = new GameObject(category.ToString(), typeof(RectTransform));
            panel.layer = gameObject.layer;
            panel.transform.SetParent(parent, false);
            panel.AddComponent<Image>().color = new Color(color.r * 0.3f, color.g * 0.3f, color.b * 0.3f, 0.85f);
            var group = UIFactory.CreateVerticalGroup(panel.transform, 8f, 14);
            UIFactory.CreateText(group, ShowcaseCatalog.CategoryLabel(category).ToUpperInvariant(), 30f, color * 1.6f, TextAlignmentOptions.Center, FontStyles.Bold, 44f);

            foreach (var entry in ShowcaseCatalog.Entries)
            {
                if (entry.category != category)
                    continue;
                var e = entry;
                var number = e.sceneName.Substring(0, 2);
                var title = e.title.Replace("Creative: ", string.Empty);
                var button = UIFactory.CreateButton(group, $"{number}  {title}", 54f, color, () => SceneLoader.Load(e.sceneName), 24f);
                var label = button.GetComponentInChildren<TextMeshProUGUI>();
                label.alignment = TextAlignmentOptions.MidlineLeft;
                label.textWrappingMode = TextWrappingModes.NoWrap;
                label.overflowMode = TextOverflowModes.Ellipsis;

                var trigger = button.gameObject.AddComponent<EventTrigger>();
                var enter = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
                enter.callback.AddListener(_ => ShowDetails(e));
                trigger.triggers.Add(enter);
            }
        }

        void ShowDetails(ShowcaseEntry entry)
        {
            if (m_DetailTitle == null)
                return;
            m_DetailTitle.text = $"{entry.title}  <size=70%><color=#9fb3d1>({ShowcaseCatalog.CategoryLabel(entry.category)})</color></size>";
            m_DetailBody.text = $"{entry.summary}\n<color=#ffd27a>Try:</color> {entry.tryThis}";
        }
    }
}
