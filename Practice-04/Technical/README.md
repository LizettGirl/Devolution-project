# Подсистемы проекта

[Содержание](../README.md) · [Сценарий](Scenario.md) · [GameManager](GameManager.md) · [GridPlane](GridPlane.md) · [UnitHealth](UnitHealth.md)

Основная сцена — [SampleScene](../../My%20project/Assets/Scenes/SampleScene.unity). Скрипты лежат в `Assets/TutorialInfo/Scripts`.

| Подсистема | Ответственность и зависимости | Код |
|---|---|---|
| Матч и волны | GameManager запускает волны и передаёт EnemyAI тип врага. Для перехода к следующей волне ждёт, пока все враги текущей волны покинут поле. | [GameManager.cs](../../My%20project/Assets/TutorialInfo/Scripts/GameManager.cs), [EnemyAI.cs](../../My%20project/Assets/TutorialInfo/Scripts/EnemyAI.cs) |
| Поле | GridPlane определяет клетку по координатам X и Z. GridWalls берёт размеры сетки из GridPlane и создаёт границы. | [GridPlane.cs](../../My%20project/Assets/TutorialInfo/Scripts/GridPlane.cs), [GridWalls.cs](../../My%20project/Assets/TutorialInfo/Scripts/GridWalls.cs) |
| Размещение | GameManager проверяет щелчок через DeploymentHud, получает клетку у GridPlane и проверяет баланс. Затем задаёт здоровье через UnitHealth и добавляет модель через OfficeDesk. | [GameManager.cs](../../My%20project/Assets/TutorialInfo/Scripts/GameManager.cs), [GridPlane.cs](../../My%20project/Assets/TutorialInfo/Scripts/GridPlane.cs), [OfficeDesk.cs](../../My%20project/Assets/TutorialInfo/Scripts/OfficeDesk.cs) |
| Экономика | Coffee и UnitHealth вызывают AddIncome для начисления мотивации. GameManager списывает цену после установки. | [Coffee.cs](../../My%20project/Assets/TutorialInfo/Scripts/Coffee.cs), [UnitHealth.cs](../../My%20project/Assets/TutorialInfo/Scripts/UnitHealth.cs), [GameManager.cs](../../My%20project/Assets/TutorialInfo/Scripts/GameManager.cs) |
| Бой | Степлер, герой и враги ищут цель через UnitHealth. При попадании TakeDamage меняет здоровье и запускает HitFeedback. | [UnitHealth.cs](../../My%20project/Assets/TutorialInfo/Scripts/UnitHealth.cs), [Stapler.cs](../../My%20project/Assets/TutorialInfo/Scripts/Stapler.cs), [StapleProjectile.cs](../../My%20project/Assets/TutorialInfo/Scripts/StapleProjectile.cs), [HeroCombat.cs](../../My%20project/Assets/TutorialInfo/Scripts/HeroCombat.cs), [EnemyAI.cs](../../My%20project/Assets/TutorialInfo/Scripts/EnemyAI.cs), [HitFeedback.cs](../../My%20project/Assets/TutorialInfo/Scripts/HitFeedback.cs) |
| Управление | PlayerMovement ограничивает движение по GridPlane и проверяет врагов через UnitHealth. GameManager переключает камеру. | [PlayerMovement.cs](../../My%20project/Assets/TutorialInfo/Scripts/PlayerMovement.cs), [CameraFollow.cs](../../My%20project/Assets/TutorialInfo/Scripts/CameraFollow.cs) |
| Интерфейс | DeploymentHud читает состояние игры из GameManager и передаёт ему команды из меню. | [DeploymentHud.cs](../../My%20project/Assets/TutorialInfo/Scripts/DeploymentHud.cs) |
| Внешний вид | OfficeDesk получает модели от GameManager. Если модель не задана, он собирает её из фигур и передаёт ссылки на детали в HitFeedback. | [OfficeDesk.cs](../../My%20project/Assets/TutorialInfo/Scripts/OfficeDesk.cs), [HitFeedback.cs](../../My%20project/Assets/TutorialInfo/Scripts/HitFeedback.cs) |

## Диаграммы классов

Для диаграмм выбрали размещение защитников, бой и волны. Эти подсистемы связаны через общие классы. Например, при установке Степлера GameManager задаёт ему здоровье через UnitHealth, а в бою Степлер через тот же класс ищет цель.

## Размещение

GridPlane определяет координаты клетки. GameManager проверяет, есть ли в массиве cells на этом месте активный защитник. У новой копии он получает UnitHealth через GetComponent.

![Размещение](UML/Placement.png)

## Бой

Степлер передаёт ссылку на цель снаряду. Снаряд проверяет активность цели и наносит урон только при попадании. Герой наносит урон сразу. UnitHealth обращается к EnemyAI за наградой только при гибели врага.

![Бой](UML/Combat.png)

## Волны

Level, Wave и SpawnPoint объявлены внутри GameManager. В Inspector номер линии начинается с 1. Перед Spawn менеджер вычитает единицу. EnemyAI.Kind выбирает один из трёх наборов характеристик. Если все враги последней волны покинули поле и компьютер уцелел, игрок побеждает.

![Волны](UML/Waves.png)

[Исходник диаграмм](https://github.com/LizettGirl/Devolution-project/tree/0c7db438dc904a713399a691730388ced6ae54ab/Practice-04/Technical/UML)
