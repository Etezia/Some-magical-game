
using System;
using UnityEngine.Localization;

namespace UnityEngine.Localization.Settings
{
    [Serializable]
    public class SettingsLocaleSelector : IStartupLocaleSelector
    {
        public Locale GetStartupLocale(ILocalesProvider availableLocales)
        {
            var settings = SettingsStorage.Load();

            if (string.IsNullOrEmpty(settings.language))
            {
                return null;
            }

            var localeIdentifier = new LocaleIdentifier(settings.language);

            return availableLocales.GetLocale(localeIdentifier);
        }
    }
}
