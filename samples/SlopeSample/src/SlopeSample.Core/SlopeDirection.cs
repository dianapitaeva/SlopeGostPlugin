namespace SlopeSample.Core;

/// <summary>
/// Решение о стороне знака уклона — чистая логика на скалярах, без Revit-типов.
/// Revit-слой сам вычисляет проекции (скалярные произведения с RightDirection вида)
/// и передаёт их сюда. Благодаря этому правило покрывается юнит-тестами без Revit.
/// </summary>
public static class SlopeDirection
{
    /// <summary>
    /// Возвращает сторону по знаку проекции на «вправо» текущего вида.
    /// Положительная проекция — вправо, отрицательная — влево.
    /// </summary>
    /// <param name="hasShoulder">Есть ли у выноски плечо (тогда используется shoulderOffset).</param>
    /// <param name="shoulderOffset">Проекция вектора (плечо − origin) на RightDirection.</param>
    /// <param name="fallbackOffset">Запасная проекция (например, от центра BoundingBox),
    /// когда плеча нет или его проекция в пределах допуска.</param>
    /// <param name="tolerance">Порог, ниже которого проекция считается нулевой.</param>
    /// <remarks>
    /// ВАЖНО: это лишь геометрия выноски/аннотации. По ГОСТ остриё «∠» должно смотреть в
    /// сторону понижения ската, т.е. направление надо брать из геометрии самого уклона
    /// (грань/ребро), а не из положения выноски. Здесь — демонстрация чистой границы;
    /// реальное правило подставляется тем же способом — скаляром на входе.
    /// </remarks>
    public static SlopeSide DetermineSide(
        bool hasShoulder,
        double shoulderOffset,
        double fallbackOffset,
        double tolerance = 1e-9)
    {
        if (hasShoulder && Math.Abs(shoulderOffset) > tolerance)
            return shoulderOffset > 0 ? SlopeSide.Right : SlopeSide.Left;

        if (Math.Abs(fallbackOffset) > tolerance)
            return fallbackOffset > 0 ? SlopeSide.Right : SlopeSide.Left;

        return SlopeSide.Right;
    }
}
