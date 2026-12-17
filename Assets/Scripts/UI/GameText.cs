using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Localization.Tables;
using UnityEngine.UI;

// Резервный словарь текстов, используется пока загружается таблица локализации GameUI
public static class GameText
{
    public const string TableName = "GameUI";
    public static readonly Dictionary<string, (string ru, string en)> Entries = new()
    {
        ["menu.title"] = ("КАПУСТА\nПРОТИВ ТЕЛЕГИ", "CABBAGE\nVS CART"),
        ["menu.play"] = ("ИГРАТЬ", "PLAY"),
        ["menu.quit"] = ("ВЫЙТИ", "QUIT"),
        ["menu.question"] = ("Бросить телегу?", "Leave the cart behind?"),
        ["menu.cancel"] = ("ОСТАТЬСЯ", "STAY"),
        ["menu.ru"] = ("RU", "RU"),
        ["menu.en"] = ("EN", "EN"),
        ["record.best"] = ("Рекорд: {0}", "Best: {0}"),
        ["record.empty"] = ("Рекорда пока нет", "No record yet"),
        ["record.new"] = ("НОВЫЙ РЕКОРД!", "NEW RECORD!"),
        ["hint.title"] = ("Что делать", "Objective"),
        ["hint.body"] = ("Ищите в сундуках капусту и полезные вещи. Относите всё к телеге, пока она не развалилась!",
                         "Search the chests for cabbages and useful items. Bring everything to the cart before it falls apart!"),
        ["hint.ok"] = ("Понятно", "Got it"),
        ["hint.skip"] = ("Нажмите Space / Enter или кликните", "Press Space / Enter or click"),
        ["hud.durability"] = ("ПРОЧНОСТЬ", "DURABILITY"),
        ["hud.cabbages"] = ("КАПУСТА", "CABBAGES"),
        ["hud.repairs"] = ("РЕМНАБОРЫ", "REPAIR KITS"),
        ["hud.delivered"] = ("В ТЕЛЕГЕ", "DELIVERED"),
        ["hud.bag"] = ("РЮКЗАК", "BAG"),
        ["hud.time"] = ("ВРЕМЯ", "TIME"),
        ["hud.hermes"] = ("ГЕРМЕС", "HERMES"),
        ["hud.aura"] = ("АУРА", "AURA"),
        ["hud.controls"] = ("WASD / Стрелки — движение, E — действие", "WASD / Arrows — move, E — interact"),
        ["prompt.open"] = ("[E] Открыть", "[E] Open"),
        ["prompt.close"] = ("[E] Закрыть", "[E] Close"),
        ["prompt.take"] = ("[E] Забрать и закрыть", "[E] Take and close"),
        ["prompt.deliver"] = ("[E] Отдать телеге", "[E] Deliver"),
        ["toast.loot"] = ("Получено: {0}", "Picked up: {0}"),
        ["toast.empty"] = ("Пусто!", "Empty!"),
        ["toast.full"] = ("Рюкзак полон! Разгрузись у телеги.", "Bag full! Unload at the cart."),
        ["toast.delivery"] = ("Передано: {0} (капуста +{1}, ремонт +{2})", "Delivered: {0} (cabbages +{1}, repair +{2})"),
        ["result.win"] = ("ПОБЕДА!", "VICTORY!"),
        ["result.lose"] = ("ТЕЛЕГА РАЗВАЛИЛАСЬ", "THE CART FELL APART"),
        ["result.time"] = ("Время забега: {0}", "Run time: {0}"),
        ["result.total"] = ("Доставлено капусты: {0} / {1}", "Cabbages delivered: {0} / {1}"),
        ["result.restart"] = ("ЕЩЁ РАЗ", "PLAY AGAIN"),
        ["result.menu"] = ("В МЕНЮ", "MAIN MENU"),
        ["error.setup"] = ("Проверьте GameRules и точки спавна", "Check GameRules and spawn points"),
        ["error.scene"] = ("Не удалось открыть сцену. Попробуйте ещё раз.", "Could not load the scene. Try again."),
        ["novel.advance"] = ("Для продолжения нажмите Space / Enter или кликните", "Press Space / Enter or click to continue"),
        ["speaker.cart"] = ("Говорящая телега", "Talking Cart"),
        ["speaker.player"] = ("Игрок", "Player"),
        ["speaker.choir"] = ("Капусты из сундуков", "Cabbages in the chests"),
        ["intro.1"] = ("Эй, выручай! Капуста спряталась по сундукам и сказала, что за пять минут я её не найду.",
                       "Hey, help me out! The cabbages hid in the chests and said I'd never find them in five minutes."),
        ["intro.2"] = ("Погоди... Ты говорящая телега? И капуста с тобой спорит? А мне-то что с этого?",
                       "Wait... You're a talking cart? And cabbages are arguing with you? What's in it for me?"),
        ["intro.3"] = ("Поможешь собрать всю капусту — я стану твоей. Собственная телега, представь!",
                       "Help me gather all the cabbages and I'm yours. Your very own cart!"),
        ["intro.4"] = ("Ну что, согласен?", "So, deal?"),
        ["choice.1"] = ("Да", "Yes"),
        ["choice.2"] = ("Да, конечно", "Yes, of course"),
        ["choice.3"] = ("Однозначно да", "Definitely yes"),
        ["intro.5"] = ("Отлично, теперь я твоя! Только го быстрее — я уже старая и разваливаюсь на ходу. Тащи заодно и ремнаборы!",
                       "Great, I'm yours! Just hurry up — I'm old and falling apart. Bring repair kits too!"),
        ["intro.6"] = ("...", "..."),
        ["win.1"] = ("Ого, реально всех собрал! Ну что, хозяин, куда поедем?",
                     "Whoa, you actually got them all! So boss, where are we going?"),
        ["win.2"] = ("Задолбали эти капусты...",
                     "I've had enough of these cabbages..."),
        ["win.3"] = ("Эй, ты куда?! А как же я?!",
                     "Hey, where are you going?! What about me?!"),
        ["win.4"] = ("...", "..."),
        ["lose.1"] = ("Хруст... А это чьё колесо покатилось?.. (Телега разваливается)",
                      "Crack... Whose wheel just rolled away?.. (The cart falls apart)"),
        ["lose.2"] = ("Ого... Даже пяти минут не понадобилось!", "Ogo... Didn't even take five minutes!")
    };

    private static StringTable table;
    public static string Code { get; private set; } = "ru";
    public static event Action Changed;

    public static void Select(string code, StringTable loaded = null)
    {
        Code = code == "en" ? "en" : "ru";
        table = loaded;
        Changed?.Invoke();
    }

    public static string Get(string key)
    {
        if (string.IsNullOrWhiteSpace(key)) return "…";
        string value = table ? table.GetEntry(key)?.Value : null;
        if (!string.IsNullOrWhiteSpace(value)) return value;
        if (!Entries.TryGetValue(key, out var copy)) return key;
        return Code == "en" ? copy.en : copy.ru;
    }

    public static string Format(string key, params object[] args)
    {
        try { return string.Format(Get(key), args); }
        catch (FormatException) { return Get(key); }
    }

    public static string Record() => RecordStorage.HasRecord
        ? Format("record.best", RecordStorage.FormatTime(RecordStorage.GetBestTime()))
        : Get("record.empty");
}

public abstract class LocalizedView : MonoBehaviour
{
    protected virtual void OnEnable()
    {
        GameText.Changed += RefreshText;
        RefreshText();
    }

    protected virtual void OnDisable() => GameText.Changed -= RefreshText;
    protected abstract void RefreshText();

    protected static void Label(TMP_Text field, string text)
    {
        if (field && field.text != text) field.text = text;
    }

    protected static void ButtonLabel(Button button, string key)
    {
        if (button) Label(button.GetComponentInChildren<TMP_Text>(true), GameText.Get(key));
    }
}
