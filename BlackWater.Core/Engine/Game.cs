using BlackWater.Core.Model;
using BlackWater.Core.Story;

namespace BlackWater.Core.Engine;

/// <summary>
/// Движок игры: показывает текущую сцену, отбирает доступные пункты выбора,
/// выполняет выбор игрока и меняет состояние игры. Ничего не печатает и не читает ввод.
/// </summary>
public class Game
{
    private readonly StoryData _story;
    private readonly CheckService _checks;

    /// <summary>Названия предметов по их идентификаторам.</summary>
    private static readonly Dictionary<string, string> ItemNames = new()
    {
        { "rusty_knife", "Ржавый нож" },
        { "doll", "Кукла" },
        { "note", "Записка ведьмы" }
    };

    /// <summary>Состояние игры. Именно его нужно сохранять после каждого хода.</summary>
    public GameState State { get; }

    /// <summary>Создаёт игру на основе сюжета и готового состояния.</summary>
    /// <param name="story">Загруженный и проверенный сюжет.</param>
    /// <param name="checks">Сервис проверок характеристик.</param>
    /// <param name="state">Состояние: новая игра или загруженное сохранение.</param>
    /// <exception cref="ArgumentNullException">Любой из аргументов равен <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Сцены из состояния нет в сюжете.</exception>
    public Game(StoryData story, CheckService checks, GameState state)
    {
        ArgumentNullException.ThrowIfNull(story);
        ArgumentNullException.ThrowIfNull(checks);
        ArgumentNullException.ThrowIfNull(state);

        if (!story.HasScene(state.SceneId))
            throw new InvalidOperationException($"Сцена '{state.SceneId}' из состояния игры не найдена в сюжете.");

        _story = story;
        _checks = checks;
        State = state;
    }

    private Scene CurrentScene => _story.GetScene(State.SceneId);

    /// <summary>Текст текущей сцены.</summary>
    public string CurrentText => CurrentScene.Text;

    /// <summary>Равно <see langword="true"/>, если игрок находится в сцене-концовке.</summary>
    public bool IsFinished => CurrentScene.IsEnding;

    /// <summary>Возвращает тексты пунктов выбора, доступных игроку в текущей сцене.</summary>
    /// <remarks>Порядок совпадает с порядком в сюжете. Номера в <see cref="Choose"/> считаются по этому списку.</remarks>
    public IReadOnlyList<string> GetAvailableChoices() =>
        GetVisibleChoices().Select(c => c.Text).ToList();

    /// <summary>Выполняет выбранный пункт: проводит проверку, применяет эффекты и переходит в следующую сцену.</summary>
    /// <param name="index">Номер пункта с нуля в списке из <see cref="GetAvailableChoices"/>.</param>
    /// <returns>Итог хода для показа игроку.</returns>
    /// <exception cref="InvalidOperationException">Игра уже окончена или сюжет описан неверно.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Пункта с таким номером нет.</exception>
    public TurnResult Choose(int index)
    {
        if (IsFinished)
            throw new InvalidOperationException("Игра окончена: выбирать больше нечего.");

        var visible = GetVisibleChoices();
        if (index < 0 || index >= visible.Count)
            throw new ArgumentOutOfRangeException(nameof(index), "Пункта с таким номером нет.");

        var (outcome, check) = Resolve(visible[index]);

        var messages = new List<string>();
        ApplyOutcome(outcome, messages);

        return new TurnResult(outcome.Text, check, messages, IsFinished);
    }

    private List<Choice> GetVisibleChoices() =>
        CurrentScene.Choices.Where(IsVisible).ToList();

    private bool IsVisible(Choice choice)
    {
        if (!string.IsNullOrWhiteSpace(choice.RequiresItem) && !State.Player.HasItem(choice.RequiresItem))
            return false;
        if (!string.IsNullOrWhiteSpace(choice.RequiresFlag) && !State.HasFlag(choice.RequiresFlag))
            return false;
        if (!string.IsNullOrWhiteSpace(choice.HiddenIfFlag) && State.HasFlag(choice.HiddenIfFlag))
            return false;

        return true;
    }

    /// <summary>Выбирает исход пункта; если есть проверка, проводит её (один бросок).</summary>
    private (Outcome Outcome, CheckResult? Check) Resolve(Choice choice)
    {
        var success = choice.OnSuccess
            ?? throw new InvalidOperationException($"У пункта '{choice.Text}' не задан исход успеха.");

        if (choice.Check is null)
            return (success, null);

        var info = choice.Check;
        CheckResult result = _checks.Perform(State.Player, info.Stat, info.Threshold, GetBonus(info));

        if (result.Success)
            return (success, result);

        var fail = choice.OnFail
            ?? throw new InvalidOperationException($"У проверки пункта '{choice.Text}' не задан исход провала.");
        return (fail, result);
    }

    /// <summary>Бонус проверки: действует, только если нужный предмет есть у игрока.</summary>
    private int GetBonus(CheckInfo check) =>
        !string.IsNullOrWhiteSpace(check.BonusItem) && State.Player.HasItem(check.BonusItem)
            ? check.Bonus
            : 0;

    /// <summary>Сначала применяет эффекты, затем переходит в следующую сцену (пустая означает «остаться»).</summary>
    private void ApplyOutcome(Outcome outcome, List<string> messages)
    {
        foreach (var effect in outcome.Effects)
            ApplyEffect(effect, messages);

        if (!string.IsNullOrWhiteSpace(outcome.NextScene))
            State.MoveToScene(outcome.NextScene);
    }

    private void ApplyEffect(Effect effect, List<string> messages)
    {
        switch (effect.Type)
        {
            case EffectType.GiveItem:
                GiveItem(effect.Value, messages);
                break;

            case EffectType.RemoveItem:
                if (State.Player.RemoveItem(effect.Value))
                    messages.Add($"Потерян предмет: {ItemNames.GetValueOrDefault(effect.Value, effect.Value)}.");
                break;

            case EffectType.SetFlag:
                State.SetFlag(effect.Value);
                break;

            case EffectType.SetPenalty:
                if (!int.TryParse(effect.Value, out int penalty) || penalty < 0)
                    throw new InvalidOperationException($"Помеха должна быть неотрицательным целым числом, указано '{effect.Value}'.");

                State.Player.SetPenalty(penalty);
                if (penalty > 0)
                    messages.Add($"Рана: -{penalty} к следующей проверке.");
                break;

            default:
                throw new InvalidOperationException($"Неизвестный тип эффекта: {effect.Type}.");
        }
    }

    /// <summary>Выдаёт предмет, различая причины отказа: уже есть или нет места.</summary>
    private void GiveItem(string itemId, List<string> messages)
    {
        if (!ItemNames.TryGetValue(itemId, out string? name))
            throw new InvalidOperationException($"Неизвестный предмет '{itemId}'.");

        if (State.Player.HasItem(itemId))
        {
            messages.Add($"У вас уже есть: {name}.");
            return;
        }

        if (!State.Player.AddItem(new Item(itemId, name)))
        {
            messages.Add($"Инвентарь полон, не взято: {name}.");
            return;
        }

        messages.Add($"Получен предмет: {name}.");
    }
}