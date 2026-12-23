
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

public sealed class LocaleSwitcher : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown languageDropdown;

    private List<Locale> locales;

    private IEnumerator Start()
    {
        yield return LocalizationSettings.InitializationOperation;

        locales = LocalizationSettings.AvailableLocales.Locales;

        var options = new List<string>();
        var selectedIndex = 0;

        for (var i = 0; i < locales.Count; i++)
        {
            options.Add(locales[i].LocaleName);

            if (locales[i] == LocalizationSettings.SelectedLocale)
            {
                selectedIndex = i;
            }
        }

        languageDropdown.ClearOptions();
        languageDropdown.AddOptions(options);
        languageDropdown.SetValueWithoutNotify(selectedIndex);
        languageDropdown.RefreshShownValue();

        languageDropdown.onValueChanged.AddListener(OnLocaleChanged);
    }

    private void OnDestroy()
    {
        if (languageDropdown != null)
        {
            languageDropdown.onValueChanged.RemoveListener(OnLocaleChanged);
        }
    }

    private void OnLocaleChanged(int index)
    {
        var locale = locales[index];
        LocalizationSettings.SelectedLocale = locale;
        SettingsStorage.SaveLanguage(locale.Identifier.Code);
    }

    public void SetLocale(string localeCode)
    {
        foreach (var locale in locales)
        {
            if (string.Equals(
                locale.Identifier.Code,
                localeCode,
                StringComparison.OrdinalIgnoreCase))
            {
                LocalizationSettings.SelectedLocale = locale;
                return;
            }
        }

        Debug.LogWarning($"Locale with code '{localeCode}' is not available.");
    }
}
