using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;

public static class GameText
{
    private static StringTable table;
    public static bool Russian => LocalizationSettings.SelectedLocale?.Identifier.Code == "ru";

    public static string Item(ItemDefinition item)
    {
        return Get(item.kind == ItemKind.Cabbage ? "cabbage" : "kit");
    }

    public static string Get(string key)
    {
        var locale = LocalizationSettings.SelectedLocale;
        if (!locale) return key;
        if (!table || table.LocaleIdentifier != locale.Identifier)
            table = LocalizationSettings.StringDatabase.GetTable("GameText");
        return table?.GetEntry(key)?.LocalizedValue ?? key;
    }
}
