using System;
using System.Drawing;

namespace GemiSeferSistemi
{
    public enum AppTheme
    {
        Light,
        Dark
    }

    public static class ThemeManager
    {
        public static AppTheme CurrentTheme { get; private set; } = AppTheme.Light;
        
        public static event Action ThemeChanged = delegate { };

        public static void ToggleTheme()
        {
            CurrentTheme = CurrentTheme == AppTheme.Light ? AppTheme.Dark : AppTheme.Light;
            ThemeChanged.Invoke();
        }

        // Color Palettes
        public static Color PrimaryBackground => CurrentTheme == AppTheme.Light 
            ? Color.FromArgb(244, 246, 249) 
            : Color.FromArgb(30, 30, 30);
            
        public static Color TopPanelBackground => CurrentTheme == AppTheme.Light 
            ? Color.FromArgb(27, 38, 59) 
            : Color.FromArgb(18, 18, 18);
            
        public static Color TextColor => CurrentTheme == AppTheme.Light 
            ? Color.Black 
            : Color.White;

        public static Color ButtonBackground => CurrentTheme == AppTheme.Light 
            ? Color.FromArgb(65, 90, 119) 
            : Color.FromArgb(50, 70, 90);
            
        public static Color ButtonSecondaryBackground => CurrentTheme == AppTheme.Light 
            ? Color.FromArgb(119, 141, 169) 
            : Color.FromArgb(70, 90, 110);
            
        public static Color GroupBoxBorder => CurrentTheme == AppTheme.Light 
            ? Color.Gray 
            : Color.DarkGray; // Ya da beyaz, ama TextColor kullanacağız genellikle
            
        public static Color TextBoxBackground => CurrentTheme == AppTheme.Light 
            ? Color.White 
            : Color.FromArgb(45, 45, 48);
            
        public static Color TextBoxForeground => CurrentTheme == AppTheme.Light 
            ? Color.Black 
            : Color.White;
    }
}
