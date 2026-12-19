# Практическая работа №4. Техническая документация игры «До 18:00»

[Работа в PDF](Practice-04.pdf) · [Пять UML-диаграмм](UML.pdf) · [Описание игры](Game.md)

## Техническая документация

- [Обзор подсистем и три диаграммы классов](Technical/README.md)
- Общие классы — [GameManager](Technical/GameManager.md), [GridPlane](Technical/GridPlane.md), [UnitHealth](Technical/UnitHealth.md)
- [Установка Степлера. Диаграммы последовательности и активности](Technical/Scenario.md)
- [Редактируемый исходник пяти диаграмм](Technical/UML/draw.py)

Для разбора выбрали установку Степлера. В [GameManager.cs](../My%20project/Assets/TutorialInfo/Scripts/GameManager.cs) метод HandleInput обрабатывает выбор и щелчок по полю, CanPlace проверяет клетку, а TryPlace ставит юнита. На диаграмме последовательности показан порядок вызовов при успешной установке. На диаграмме активности видно, в каких случаях игра отменяет попытку до списания мотивации.
