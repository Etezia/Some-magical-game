using System;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace Game.Localization
{
    //[Serializable]
    //public class SettingsLocaleSelector : IStartupLocaleSelector
    //{
    //    public Locale GetStartupLocale(ILocalesProvider availableLocales)
    //    {
    //        var settings = SettingsStorage.Load();  что блять такое settingsstorage???

    //        if (string.IsNullOrEmpty(settings.language))
    //        {
    //            return null;
    //        }

    //        var localeIdentifier = new LocaleIdentifier(settings.language);

    //        return availableLocales.GetLocale(localeIdentifier);
    //    }
    //}
}