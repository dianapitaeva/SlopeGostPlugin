# SlopeSample — скелет Revit-плагина

Минимальный пример архитектуры из [docs/dev-guide.md](../../docs/dev-guide.md):
**тонкий Revit-слой + чистое тестируемое ядро**. Это не рабочий плагин, а образец структуры,
от которого можно отталкиваться при старте нового инструмента.

## Структура

```
SlopeSample/
  src/SlopeSample.Core/    — чистый C# (net8.0), БЕЗ ссылки на Revit. Вся логика + правила.
  src/SlopeSample.Revit/   — тонкая обёртка (net8.0-windows): команда, приложение, транзакции.
  tests/SlopeSample.Core.Tests/ — xUnit на ядро, запускается без Revit.
```

## Что демонстрирует

| Принцип | Где смотреть |
|---|---|
| Логика в чистом ядре, без Revit-типов | `SlopeDirection.DetermineSide` принимает скаляры, а не `XYZ` |
| Идемпотентность (символ не накапливается) | `SlopeText.BuildPrefix` |
| Символы уклона в одном месте + требование шрифта | `SlopeSymbols` |
| Узкий фильтр выбора (только уклоны) | `SpotSlopeSelectionFilter` (категория `OST_SpotSlopes`) |
| Идемпотентная лента (не падает, если вкладка есть) | `SlopeSampleApp.GetOrCreatePanel` |
| Данные собираются до `tx.Start()`, одна транзакция | `SlopeSampleCommand.Execute` |
| `RevitAPI.dll` не копируется в output | `Private=false` / `ExcludeAssets=runtime` в `.csproj` |
| `.addin` копируется рядом с DLL | `<None Include="SlopeSample.addin" ...>` |

> **Граница ядра.** Скалярные проекции (`DotProduct` с `RightDirection`) считает Revit-слой
> (`SlopeSampleCommand.ResolveSide`) и передаёт числа в ядро. Поэтому правило стороны
> покрывается юнит-тестами без запущенного Revit.
>
> **Важно про направление.** В примере сторона берётся из геометрии выноски — это упрощение
> для демонстрации границы. По ГОСТ остриё «∠» должно смотреть в сторону понижения ската, т.е.
> в реальном плагине в ядро нужно подавать проекцию, посчитанную из геометрии самого уклона.

## Запуск тестов (Revit не нужен)

```bash
dotnet test tests/SlopeSample.Core.Tests/
```

## Сборка Revit-слоя

Требует пакета `Autodesk.Revit.Sdk.Refs.2026` (NuGet-restore). При сборке DLL и `.addin`
копируются в `%AppData%\Autodesk\Revit\Addins\2026\`. Перед использованием замени `VendorId`
и `ClientId` в `SlopeSample.addin` на свои.
