using System.Configuration;

namespace LibraryApp.Properties
{
    internal sealed class Settings : ApplicationSettingsBase
    {
        private static readonly Settings _default = (Settings)Synchronized(new Settings());
        public static Settings Default => _default;

        [UserScopedSetting]
        [DefaultSettingValue("False")]
        public bool IsDarkTheme
        {
            get => (bool)this["IsDarkTheme"];
            set => this["IsDarkTheme"] = value;
        }
    }
}