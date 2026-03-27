using System.Drawing;

namespace Query_Manager.Services
{
    public class ThemeColors
    {
        // Backgrounds
        public Color FormBackground { get; set; }
        public Color PanelBackground { get; set; }
        public Color InputBackground { get; set; }
        public Color LogBackground { get; set; }
        public Color StatusBarBackground { get; set; }

        // Foregrounds
        public Color TextPrimary { get; set; }
        public Color TextSecondary { get; set; }
        public Color TextMuted { get; set; }

        // Tab colors
        public Color TabActiveBackground { get; set; }
        public Color TabInactiveBackground { get; set; }
        public Color TabActiveForeground { get; set; }
        public Color TabInactiveForeground { get; set; }
        public Color TabBorder { get; set; }

        // Grid
        public Color GridBackground { get; set; }
        public Color GridHeaderBackground { get; set; }
        public Color GridSelectionBackground { get; set; }
        public Color GridLine { get; set; }

        // Accent colors (shared between themes)
        public Color AccentBlue { get; set; }
        public Color AccentGreen { get; set; }
        public Color AccentOrange { get; set; }
        public Color AccentRed { get; set; }
        public Color AccentTitle { get; set; }

        // Tree
        public Color TreeBackground { get; set; }
        public Color TreeGroupForeground { get; set; }
        public Color TreeQueryEnabledForeground { get; set; }
        public Color TreeQueryDisabledForeground { get; set; }

        // Button text on accent backgrounds
        public Color ButtonForeground { get; set; }
    }

    public static class ThemeManager
    {
        public static ThemeColors Dark { get; } = new ThemeColors
        {
            FormBackground = Color.FromArgb(30, 30, 46),
            PanelBackground = Color.FromArgb(30, 30, 46),
            InputBackground = Color.FromArgb(49, 50, 68),
            LogBackground = Color.FromArgb(17, 17, 27),
            StatusBarBackground = Color.FromArgb(24, 24, 37),

            TextPrimary = Color.FromArgb(205, 214, 244),
            TextSecondary = Color.FromArgb(186, 194, 222),
            TextMuted = Color.FromArgb(108, 112, 134),

            TabActiveBackground = Color.FromArgb(55, 56, 76),
            TabInactiveBackground = Color.FromArgb(30, 30, 46),
            TabActiveForeground = Color.FromArgb(205, 214, 244),
            TabInactiveForeground = Color.FromArgb(127, 132, 156),
            TabBorder = Color.FromArgb(69, 71, 90),

            GridBackground = Color.FromArgb(36, 36, 51),
            GridHeaderBackground = Color.FromArgb(49, 50, 68),
            GridSelectionBackground = Color.FromArgb(69, 71, 90),
            GridLine = Color.FromArgb(69, 71, 90),

            AccentBlue = Color.FromArgb(137, 180, 250),
            AccentGreen = Color.FromArgb(166, 227, 161),
            AccentOrange = Color.FromArgb(250, 179, 135),
            AccentRed = Color.FromArgb(243, 139, 168),
            AccentTitle = Color.FromArgb(137, 180, 250),

            TreeBackground = Color.FromArgb(36, 36, 51),
            TreeGroupForeground = Color.FromArgb(137, 180, 250),
            TreeQueryEnabledForeground = Color.FromArgb(166, 227, 161),
            TreeQueryDisabledForeground = Color.FromArgb(108, 112, 134),

            ButtonForeground = Color.FromArgb(30, 30, 46)
        };

        public static ThemeColors Light { get; } = new ThemeColors
        {
            FormBackground = Color.FromArgb(239, 241, 245),
            PanelBackground = Color.FromArgb(239, 241, 245),
            InputBackground = Color.FromArgb(255, 255, 255),
            LogBackground = Color.FromArgb(230, 233, 239),
            StatusBarBackground = Color.FromArgb(220, 224, 232),

            TextPrimary = Color.FromArgb(38, 42, 56),
            TextSecondary = Color.FromArgb(76, 79, 105),
            TextMuted = Color.FromArgb(124, 127, 147),

            TabActiveBackground = Color.FromArgb(210, 215, 228),
            TabInactiveBackground = Color.FromArgb(239, 241, 245),
            TabActiveForeground = Color.FromArgb(38, 42, 56),
            TabInactiveForeground = Color.FromArgb(124, 127, 147),
            TabBorder = Color.FromArgb(188, 192, 204),

            GridBackground = Color.FromArgb(255, 255, 255),
            GridHeaderBackground = Color.FromArgb(220, 224, 232),
            GridSelectionBackground = Color.FromArgb(188, 192, 204),
            GridLine = Color.FromArgb(205, 210, 220),

            AccentBlue = Color.FromArgb(30, 102, 245),
            AccentGreen = Color.FromArgb(64, 160, 43),
            AccentOrange = Color.FromArgb(223, 142, 29),
            AccentRed = Color.FromArgb(210, 15, 57),
            AccentTitle = Color.FromArgb(30, 102, 245),

            TreeBackground = Color.FromArgb(255, 255, 255),
            TreeGroupForeground = Color.FromArgb(30, 102, 245),
            TreeQueryEnabledForeground = Color.FromArgb(64, 160, 43),
            TreeQueryDisabledForeground = Color.FromArgb(124, 127, 147),

            ButtonForeground = Color.FromArgb(255, 255, 255)
        };

        public static ThemeColors GetTheme(string name)
        {
            return name == "Light" ? Light : Dark;
        }
    }
}
