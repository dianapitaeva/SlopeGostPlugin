namespace SlopeSample.Core;

/// <summary>
/// Коды символов уклона в одном месте.
/// ВНИМАНИЕ: это глифы Private Use Area конкретного шрифта (U+E94A / U+E900),
/// а НЕ символ «угол» U+2220. Отрендерятся только тем шрифтом, в котором эти глифы
/// определены, — он должен использоваться в типе аннотации уклона.
/// Записаны ASCII-escape-последовательностями, чтобы не пострадать при копировании.
/// </summary>
public static class SlopeSymbols
{
    /// <summary>Знак «уклон понижается вправо».</summary>
    public const string Right = "\uE94A";

    /// <summary>Знак «уклон понижается влево».</summary>
    public const string Left = "\uE900";

    /// <summary>Все наши символы — для очистки строки перед повторной вставкой.</summary>
    public static readonly string[] All = { Right, Left };

    /// <summary>Символ для заданной стороны уклона.</summary>
    public static string For(SlopeSide side) => side == SlopeSide.Left ? Left : Right;
}
