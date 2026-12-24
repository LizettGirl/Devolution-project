using UnityEngine;
using UnityEngine.UIElements;

internal sealed class DeploymentHud
{
    readonly PanelSettings settings;
    readonly VisualElement header;
    readonly VisualElement tray;
    readonly VisualElement modal;
    readonly Label[] buttons = new Label[4];
    enum Page { Main, Levels, Controls }
    Page page;
    Page lastPage;
    private bool wasOpen;
    readonly Label balance;
    readonly Label wave;
    readonly Label pc;
    readonly Label hint;
    readonly Label title;
    readonly Label detail;
    readonly Label daily;
    readonly VisualElement[] cards = new VisualElement[4];
    readonly VisualElement[] bars = new VisualElement[4];
    readonly Label[] states = new Label[4];
    static readonly string[] roles = { "Даёт мотивацию", "Стреляет скобами", "Защита линии", "Ближний бой" };
    static readonly string[] accents = { "FFD078", "78DDC0", "FF9979", "ABBFFF" };

    public DeploymentHud(Transform owner, Sprite[] icons)
    {
        settings = Object.Instantiate(Resources.Load<PanelSettings>("OfficePanel"));
        settings.themeStyleSheet = Resources.Load<ThemeStyleSheet>("Deployment");
        settings.scaleMode = PanelScaleMode.ScaleWithScreenSize;
        settings.referenceResolution = new Vector2Int(1280, 720);
        settings.screenMatchMode = PanelScreenMatchMode.Expand;
        GameObject go = new GameObject("Рабочий день");
        go.SetActive(false);
        go.transform.SetParent(owner, false);
        UIDocument doc = go.AddComponent<UIDocument>();
        doc.panelSettings = settings;
        go.SetActive(true);
        VisualElement root = doc.rootVisualElement;
        root.styleSheets.Add(Resources.Load<StyleSheet>("DeploymentStyles"));
        header = Box(root, "header");
        Text(header, "brand", "ДО 18:00");
        daily = Text(header, "daily");
        balance = Text(header, "metric");
        wave = Text(header, "metric");
        pc = Text(header, "metric");
        tray = Box(root, "tray");
        hint = Text(tray, "hint");
        VisualElement row = Box(tray, "row");
        for (int i = 0; i < 4; i++)
        {
            ColorUtility.TryParseHtmlString("#" + accents[i], out Color accent);
            VisualElement card = Box(row, "card");
            cards[i] = card;
            Image icon = new Image
            {
                name = "character-icon-" + (i + 1),
                sprite = icons[i],
                scaleMode = ScaleMode.ScaleToFit,
                pickingMode = PickingMode.Ignore
            };
            icon.AddToClassList("portrait");
            if (!icons[i])
            {
                icon.generateVisualContent += DrawPlaceholder;
            }
            card.Add(icon);
            Label tab = Text(card, "tab", (i + 1).ToString());
            tab.style.backgroundColor = accent;
            Text(card, "name", GameManager.unitNames[i]);
            Text(card, "role", roles[i]);
            states[i] = Text(card, "state");
            bars[i] = Box(card, "bar");
            bars[i].style.backgroundColor = accent;
        }
        modal = Box(root, "modal");
        VisualElement sheet = Box(modal, "sheet");
        Text(sheet, "stamp", "ОТДЕЛ КАДРОВ     /     РАБОЧАЯ СМЕНА");
        title = Text(sheet, "title");
        detail = Text(sheet, "detail");
        for (int i = 0; i < buttons.Length; i++)
            buttons[i] = Text(sheet, "action");
    }

    private static void DrawPlaceholder(MeshGenerationContext ctx)
    {
        Painter2D pen = ctx.painter2D;
        pen.fillColor = new Color(.49f, .54f, .59f);
        pen.BeginPath();
        pen.Arc(new Vector2(26, 18), 9, 0, 360);
        pen.Fill();
        pen.BeginPath();
        pen.Arc(new Vector2(26, 45), 16, 180, 360);
        pen.ClosePath();
        pen.Fill();
    }
    static VisualElement Box(VisualElement parent, string css)
    {
        VisualElement box = new VisualElement();
        box.AddToClassList(css);
        parent.Add(box);
        return box;
    }
    static Label Text(VisualElement parent, string css, string text = "")
    {
        Label label = new Label(text);
        label.AddToClassList(css);
        parent.Add(label);
        return label;
    }

    public void Dispose()
    {
        Object.Destroy(settings);
    }
    static bool Over(VisualElement element)
    {
        Vector2 p = Input.mousePosition;
        p.y = Screen.height - p.y;
        return element.panel != null && element.worldBound.Contains(RuntimePanelUtils.ScreenToPanel(element.panel, p));
    }

    private void Show(string heading, string info, params string[] actions)
    {
        title.text = heading;
        detail.text = info;
        for (int i = 0; i < buttons.Length; i++)
        {
            buttons[i].style.display = i < actions.Length ? DisplayStyle.Flex : DisplayStyle.None;
            if (i < actions.Length)
            {
                buttons[i].text = actions[i];
            }
        }
    }

    private void Window(GameManager g)
    {
        if (g.paused || g.ended)
        {
            string info = $"Уровень {g.level + 1}     /     Волна {g.wave + 1} из {g.waves.Length}     /     ПК   {g.integrity} из 3";
            if (g.paused)
            {
                Show("Пауза", info, "Продолжить    [Esc]", "Выйти в главное меню");
            }
            else if (!g.won)
            {
                Show("Вы уволены!", info, "Попробовать снова", "Главное меню");
            }
            else if (g.level + 1 < g.levels.Length)
            {
                Show("18:00. Рабочий день окончен!", info, "Следующий уровень", "Главное меню");
            }
            else
            {
                Show("18:00. Рабочий день окончен!", "Последняя смена завершена", "Выбрать уровень", "Главное меню");
            }
        }
        else if (page == Page.Levels)
        {
            Show("Уровни", "Выберите рабочую смену", "1    /    Отчёты", "2    /    Долги", "3    /    Дедлайн", "Назад");
        }
        else if (page == Page.Controls)
        {
            Show("Управление", "1   Кофе     2   Степлер     3   Обед     4   Перекур\n\n" +
                "ЛКМ   Выбрать карточку или поставить юнита\nПовторный выбор или ПКМ   Отменить\nEsc   Пауза или продолжение\n\n" +
                "Перекур     W / S   Вперёд и назад     Мышь   Обзор\nЛКМ   Удар     R   Вернуться к полю", "Назад");
        }
        else
        {
            Show("До 18:00", "Защитите компьютер и продержитесь до конца смены.", "Играть", "Уровни", "Управление", "Выход");
        }
    }

    public void MenuInput(GameManager g, bool click, bool escape)
    {
        int choice = -1;
        if (click)
        {
            for (int i = 0; i < buttons.Length; i++)
            {
                if (buttons[i].resolvedStyle.display != DisplayStyle.None && Over(buttons[i]))
                {
                    choice = i;
                }
            }
        }
        if (g.inMenu)
        {
            if (escape || (choice == 3 && page == Page.Levels) || (choice == 0 && page == Page.Controls))
            {
                page = Page.Main;
            }
            else if (page == Page.Levels && choice >= 0)
            {
                g.Play(choice);
            }
            else if (page == Page.Main)
            {
                if (choice == 0)
                {
                    g.Play(0);
                }
                if (choice == 1)
                {
                    page = Page.Levels;
                }
                if (choice == 2)
                {
                    page = Page.Controls;
                }
                if (choice == 3)
                {
#if UNITY_EDITOR
                    UnityEditor.EditorApplication.isPlaying = false;
#else
                    Application.Quit();
#endif
                }
            }
            return;
        }
        if (choice == 1)
        {
            g.Reload(GameManager.MainMenu);
        }
        else if (choice == 0 || Input.GetKeyDown(KeyCode.Return) || escape && g.paused)
        {
            if (g.paused)
            {
                g.TogglePause();
            }
            else if (!g.won)
            {
                g.Replay();
            }
            else if (g.level + 1 < g.levels.Length)
            {
                g.Reload(g.level + 1);
            }
            else
            {
                g.Reload(GameManager.LevelMenu);
            }
        }
    }

    public void OpenLevels()
    {
        page = Page.Levels;
    }

    public bool Hit(out int card)
    {
        card = -1;
        for (int i = 0; i < 4; i++)
        {
            if (Over(cards[i]))
            {
                card = i;
                return true;
            }
        }
        return Over(header) || Over(tray);
    }

    public void Refresh(GameManager g)
    {
        header.style.display = g.inMenu ? DisplayStyle.None : DisplayStyle.Flex;
        tray.style.display = g.inMenu ? DisplayStyle.None : DisplayStyle.Flex;
        bool window = g.inMenu || g.paused || g.ended;
        modal.style.display = window ? DisplayStyle.Flex : DisplayStyle.None;
        // Обновляем текст окна только при открытии или смене страницы.
        if (window && (!wasOpen || lastPage != page))
        {
            Window(g);
            lastPage = page;
        }
        wasOpen = window;
        if (g.inMenu)
        {
            return;
        }
        daily.text = "Уровень    " + (g.level + 1);
        balance.text = "Мотивация    " + g.motivation;
        wave.text = $"Волна    {g.wave + 1} / {g.waves.Length}";
        pc.text = $"Прочность ПК    {g.integrity} / 3";
        pc.EnableInClassList("danger", g.integrity <= 1);
        UpdateHint(g);
        UpdateCards(g);
    }

    private void UpdateHint(GameManager g)
    {
        bool pending = g.Waiting;
        if (g.selected >= 0)
        {
            hint.text = GameManager.unitNames[g.selected] + "    /    ЛКМ — поставить     ПКМ — отменить";
        }
        else if (pending)
        {
            hint.text = "До волны   " + Mathf.CeilToInt(g.nextSpawn - Time.time) + " с     /     Выберите предмет";
        }
        else
        {
            hint.text = $"Врагов в волне   {g.remaining}      /      1–4   Выбор      ПКМ   Отмена      Esc   Пауза";
        }
        if (g.controlling)
        {
            hint.text = $"Перекур    {g.HeroHP} / {g.hp[3]}      W / S   Движение      ЛКМ   Удар      R   Выход";
        }
    }

    private void UpdateCards(GameManager g)
    {
        for (int i = 0; i < 4; i++)
        {
            float left = g.ready[i] - Time.time;
            int missing = g.price[i] - g.motivation;
            string reason;
            if (g.controlling)
            {
                reason = "Управление";
            }
            else if (left > 0)
            {
                reason = Mathf.CeilToInt(left) + " с";
            }
            else if (missing > 0)
            {
                reason = "Не хватает " + missing;
            }
            else if (g.selected == i)
            {
                reason = "Выбрано";
            }
            else
            {
                reason = "Готово";
            }

            states[i].text = g.price[i] + " мот.    /    " + reason;
            cards[i].EnableInClassList("selected", g.selected == i);
            cards[i].EnableInClassList("blocked", g.controlling || left > 0 || missing > 0);
            bars[i].style.width = Length.Percent(100 * Mathf.Clamp01(1 - left / g.cooldown[i]));
        }
    }
}
