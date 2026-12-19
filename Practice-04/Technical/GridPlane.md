# GridPlane

[Обзор](README.md) · [Исходный код с XML-комментариями](../../My%20project/Assets/TutorialInfo/Scripts/GridPlane.cs)

Переводит координаты между клетками и миром Unity. Компонент Plane задаёт геометрию сетки для размещения, движения и появления врагов.

Файл — `Assets/TutorialInfo/Scripts/GridPlane.cs`.

## GetCellCenter

`public Vector3 GetCellCenter(int column, int row)`

Вычисляет центр клетки на высоте поля.

- `column` — Номер столбца по X с нуля.
- `row` — Номер строки по Z с нуля.
- Результат — Vector3 в мировых координатах.

Индексы не ограничивает. Spawn специально передаёт column равным columns, чтобы враг появился справа за полем. Состояние не меняет.

## TryGetCell

`public bool TryGetCell(Vector3 worldPosition, out int column, out int row)`

Определяет клетку по мировым X и Z точки.

- `worldPosition` — Мировая точка, например hit.point после попадания луча.
- `column` — Выходной индекс столбца.
- `row` — Выходной индекс строки.
- Результат — true внутри поля, иначе false.

Записывает оба индекса даже при false. Используйте их для массива только при true. Правая и дальняя границы исключены. Нужен положительный размер клетки и сетка вдоль мировых осей.

## Пример вызова

Вариант обработки попадания луча внутри GameManager. Переменная hit имеет тип RaycastHit.

```csharp
if (!grid.TryGetCell(hit.point, out int x, out int y)) return;
Vector3 center = grid.GetCellCenter(x, y);
highlight.transform.position = center + Vector3.up * .016f;
```

Сначала проверяем границы, затем немного поднимаем подсветку над полем. Свободна ли клетка, решает CanPlace.
