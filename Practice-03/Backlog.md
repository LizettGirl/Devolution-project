# Первоначальный бэклог
[Описание](README.md) · [WBS и сроки](WBS.md) · [Открыть задачи с меткой Backlog](https://github.com/LizettGirl/Devolution-project/issues/?q=is%3Aissue+label%3ABacklog)

В GitHub Issues начальное состояние обозначено меткой **Backlog**. При начале работы снимаем метку, после проверки результата закрываем задачу. P0 — основа проекта, P1 — прохождение MVP, P2 — завершение демо. В каждой задаче есть проверяемый результат. Для Жанны ответственный указан в тексте до подключения аккаунта.

| Issue | WBS | Задача | Исполнитель | Чел.-ч | Приоритет | Зависит от |
|---|---|---|---|---:|---|---|
| [#1](https://github.com/LizettGirl/Devolution-project/issues/1) | 1.1 | Сверить версию прототипа с main | Ангелина | 2 | P0 | — |
| [#2](https://github.com/LizettGirl/Devolution-project/issues/2) | 1.2 | Упростить управление в GameManager | Жанна | 3 | P0 | [#1](https://github.com/LizettGirl/Devolution-project/issues/1) |
| [#3](https://github.com/LizettGirl/Devolution-project/issues/3) | 1.3 | Настроить мотивацию и две карточки MVP | Елизавета | 3 | P0 | [#1](https://github.com/LizettGirl/Devolution-project/issues/1) |
| [#4](https://github.com/LizettGirl/Devolution-project/issues/4) | 2.1 | Связать выбор и установку с клетками | Елизавета | 3 | P1 | [#2](https://github.com/LizettGirl/Devolution-project/issues/2), [#3](https://github.com/LizettGirl/Devolution-project/issues/3) |
| [#5](https://github.com/LizettGirl/Devolution-project/issues/5) | 2.2 | Адаптировать стрелка и отчёт под пять линий | Жанна | 3 | P1 | [#2](https://github.com/LizettGirl/Devolution-project/issues/2) |
| [#6](https://github.com/LizettGirl/Devolution-project/issues/6) | 2.3 | Завершить управление пачкой сигарет | Жанна | 4 | P1 | [#4](https://github.com/LizettGirl/Devolution-project/issues/4), [#5](https://github.com/LizettGirl/Devolution-project/issues/5) |
| [#7](https://github.com/LizettGirl/Devolution-project/issues/7) | 2.4 | Подготовить настройки первого уровня | Ангелина | 3 | P1 | [#1](https://github.com/LizettGirl/Devolution-project/issues/1) |
| [#8](https://github.com/LizettGirl/Devolution-project/issues/8) | 2.5 | Заменить одиночное появление волнами и добавить исход матча | Жанна | 4 | P1 | [#5](https://github.com/LizettGirl/Devolution-project/issues/5), [#7](https://github.com/LizettGirl/Devolution-project/issues/7) |
| [#9](https://github.com/LizettGirl/Devolution-project/issues/9) | 2.6 | Показать волну, прочность и результат матча | Елизавета | 3 | P1 | [#4](https://github.com/LizettGirl/Devolution-project/issues/4), [#8](https://github.com/LizettGirl/Devolution-project/issues/8) |
| [#10](https://github.com/LizettGirl/Devolution-project/issues/10) | 2.7 | Проверить MVP в сборке Windows | Ангелина | 3 | P1 | [#6](https://github.com/LizettGirl/Devolution-project/issues/6), [#9](https://github.com/LizettGirl/Devolution-project/issues/9) |
| [#11](https://github.com/LizettGirl/Devolution-project/issues/11) | 3.1 | Добавить кофе и перерыв на обед | Ангелина | 3 | P2 | [#4](https://github.com/LizettGirl/Devolution-project/issues/4), [#5](https://github.com/LizettGirl/Devolution-project/issues/5) |
| [#12](https://github.com/LizettGirl/Devolution-project/issues/12) | 3.2 | Настроить долг, дедлайн и ещё два уровня | Ангелина | 3 | P2 | [#8](https://github.com/LizettGirl/Devolution-project/issues/8) |
| [#13](https://github.com/LizettGirl/Devolution-project/issues/13) | 3.3 | Собрать меню, четыре карточки и переходы | Елизавета | 5 | P2 | [#9](https://github.com/LizettGirl/Devolution-project/issues/9), [#11](https://github.com/LizettGirl/Devolution-project/issues/11), [#12](https://github.com/LizettGirl/Devolution-project/issues/12) |
| [#14](https://github.com/LizettGirl/Devolution-project/issues/14) | 3.4 | Оформить стол и добавить звук | Елизавета | 4 | P2 | [#1](https://github.com/LizettGirl/Devolution-project/issues/1) |
| [#15](https://github.com/LizettGirl/Devolution-project/issues/15) | 4.1 | Исправить блокирующие ошибки и собрать демо | Жанна | 4 | P2 | [#10](https://github.com/LizettGirl/Devolution-project/issues/10), [#13](https://github.com/LizettGirl/Devolution-project/issues/13), [#14](https://github.com/LizettGirl/Devolution-project/issues/14) |
| [#16](https://github.com/LizettGirl/Devolution-project/issues/16) | 4.2 | Провести приёмку и описать запуск | Ангелина | 3 | P2 | [#15](https://github.com/LizettGirl/Devolution-project/issues/15) |
