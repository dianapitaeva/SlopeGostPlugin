namespace SlopeSample.Core;

/// <summary>
/// Чистые строковые операции над префиксом аннотации — без Revit, тестируются напрямую.
/// </summary>
public static class SlopeText
{
    /// <summary>
    /// Удаляет все известные символы уклона из строки (в начале — вместе с лидирующими
    /// пробелами, которые мы сами добавляли). Прочие пробелы пользователя не трогаем.
    /// </summary>
    public static string StripSymbols(string? value)
    {
        if (string.IsNullOrEmpty(value))
            return string.Empty;

        string result = value;
        foreach (string symbol in SlopeSymbols.All)
            result = result.Replace(symbol, string.Empty);

        return result;
    }

    /// <summary>
    /// Строит новый префикс: вычищает старый символ уклона и дописывает нужный в начало.
    /// Идемпотентно — повторный вызов с тем же символом даёт тот же результат, символы
    /// не накапливаются.
    /// </summary>
    public static string BuildPrefix(string? existingPrefix, SlopeSide side)
    {
        string rest = StripSymbols(existingPrefix);
        return SlopeSymbols.For(side) + rest;
    }
}
