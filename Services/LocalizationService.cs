using System;
using System.Globalization;
using System.Linq;
using System.Windows;

namespace Godineitor.Services;

public sealed class LocalizationService
{
    private const string ResourcePrefix = "Resources/Strings.";

    public void SetLanguage(string cultureName)
    {
        var culture = new CultureInfo(cultureName);
        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;

        var newDictionary = new ResourceDictionary
        {
            Source = new Uri($"{ResourcePrefix}{culture.Name}.xaml", UriKind.Relative)
        };

        var dictionaries = System.Windows.Application.Current.Resources.MergedDictionaries;
        var existing = dictionaries.FirstOrDefault(d => d.Source != null && d.Source.OriginalString.StartsWith(ResourcePrefix, StringComparison.OrdinalIgnoreCase));
        if (existing != null)
        {
            dictionaries.Remove(existing);
        }

        dictionaries.Add(newDictionary);
    }
}
