using UnityEngine;

namespace QuestApp.UI
{
    public readonly struct ThemePalette
    {
        public readonly Color Background;
        public readonly Color Panel;
        public readonly Color PanelEdge;
        public readonly Color Accent;
        public readonly Color AccentSecondary;
        public readonly Color Text;
        public readonly Color MutedText;
        public readonly Color Button;
        public readonly Color ButtonHover;

        public ThemePalette(
            Color background,
            Color panel,
            Color panelEdge,
            Color accent,
            Color accentSecondary,
            Color text,
            Color mutedText,
            Color button,
            Color buttonHover)
        {
            Background = background;
            Panel = panel;
            PanelEdge = panelEdge;
            Accent = accent;
            AccentSecondary = accentSecondary;
            Text = text;
            MutedText = mutedText;
            Button = button;
            ButtonHover = buttonHover;
        }

        public static ThemePalette Get(int index)
        {
            if (index == 1)
            {
                return new ThemePalette(
                    Hex("#071A20"), Hex("#0B2530"), Hex("#17495A"),
                    Hex("#43E4D0"), Hex("#56A8FF"), Hex("#F2FEFF"),
                    Hex("#9BBCC4"), Hex("#123B48"), Hex("#1C6874"));
            }

            return new ThemePalette(
                Hex("#090816"), Hex("#171329"), Hex("#392B61"),
                Hex("#A98BFF"), Hex("#55D8F2"), Hex("#F7F4FF"),
                Hex("#B8B1CF"), Hex("#282044"), Hex("#44356F"));
        }

        private static Color Hex(string value)
        {
            ColorUtility.TryParseHtmlString(value, out Color color);
            return color;
        }
    }
}
