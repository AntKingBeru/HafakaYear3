// Shared colors and small UI Toolkit building blocks for the Hafaka editor tools.
using UnityEngine;
using UnityEngine.UIElements;

namespace Hafaka.EditorTools
{
    public static class DataStudioStyles
    {
        public static readonly Color BannedRed = new(0.95f, 0.35f, 0.35f);
        public static readonly Color WarningAmber = new(1f, 0.75f, 0.3f);
        public static readonly Color Muted = new(0.62f, 0.62f, 0.62f);

        public static Label Title(string text)
        {
            var label = new Label(text)
            {
                style =
                {
                    fontSize = 16,
                    unityFontStyleAndWeight = FontStyle.Bold,
                    marginBottom = 4
                }
            };
            return label;
        }

        public static Label SectionHeader(string text)
        {
            var label = new Label(text)
            {
                style =
                {
                    fontSize = 13,
                    unityFontStyleAndWeight = FontStyle.Bold,
                    marginTop = 12,
                    marginBottom = 2
                }
            };
            return label;
        }

        // NOTE: Small colored pill, e.g. "BANNED" or "2 issues".
        public static Label Badge(string text, Color background)
        {
            var badge = new Label(text)
            {
                style =
                {
                    backgroundColor = background,
                    color = Color.white,
                    unityFontStyleAndWeight = FontStyle.Bold,
                    fontSize = 10,
                    paddingLeft = 5,
                    paddingRight = 5,
                    paddingTop = 1,
                    paddingBottom = 1,
                    borderTopLeftRadius = 3,
                    borderTopRightRadius = 3,
                    borderBottomLeftRadius = 3,
                    borderBottomRightRadius = 3,
                    marginLeft = 6,
                    alignSelf = Align.Center
                }
            };
            return badge;
        }

        // NOTE: Wrapped, colored text for previews and warnings.
        public static Label Note(string text, Color color)
        {
            var label = new Label(text)
            {
                style =
                {
                    color = color,
                    whiteSpace = WhiteSpace.Normal,
                    marginTop = 1
                }
            };
            return label;
        }

        public static void SetVisible(VisualElement element, bool isVisible) =>
            element.style.display = isVisible ? DisplayStyle.Flex : DisplayStyle.None;
    }
}