using SH.GameLogic.Game;
public class PolicyDeck
{
    private Stack<Policy> drawPile;
    private List<Policy> discardPile;
    private Random random;
    public int RemainingCount => drawPile.Count;

    public PolicyDeck(int seed)
    {
        random = new Random(seed);
        InitializeDeck();
        discardPile = new List<Policy>();
    }

    private void InitializeDeck()
    {
        var policies = new List<Policy>();
        for (int i = 0; i < 11; i++)
            policies.Add(new Policy(PolicyType.Fascist));
        for (int i = 0; i < 6; i++)
            policies.Add(new Policy(PolicyType.Liberal));

        Shuffle(policies);                    // Перемешать List
        drawPile = new Stack<Policy>(policies); // Stack берёт последний элемент как Top
    }

    // Fisher-Yates shuffle
    private void Shuffle(List<Policy> list)
    {
        LogDeck(list, "Before Shuffle");
        Console.WriteLine($"Shuffling policies... {list.ToString}");
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
        LogDeck(list, "After Shuffle");
    }

    // Президент берёт 3 карты сверху
    public List<Policy> DrawThree()
    {
        EnsureEnoughCards(3);
        return new List<Policy>
        {
            drawPile.Pop(),
            drawPile.Pop(),
            drawPile.Pop()
        };
    }

    // Policy Peek: посмотреть 3 верхние без изменения порядка
    public List<Policy> PeekThree()
    {
        EnsureEnoughCards(3);
        return drawPile.Take(3).ToList(); // Stack.Take() не меняет стек
    }

    // Chaos rule: открыть верхнюю карту
    public Policy DrawTopCard()
    {
        EnsureEnoughCards(1);
        return drawPile.Pop();
    }

    public void Discard(Policy policy)
    {
        discardPile.Add(policy);
    }

    // Проверка: если < 3 карт — перетасовать с Discard
    private void EnsureEnoughCards(int needed)
    {
        if (drawPile.Count < needed)
            ReshuffleDiscard();
    }
    private void ReshuffleDiscard()
    {
        var remaining = drawPile.ToList();
        remaining.AddRange(discardPile);
        discardPile.Clear();

        Shuffle(remaining);
        drawPile = new Stack<Policy>(remaining);
    }

    private void LogDeck(List<Policy> list, string label = "Deck")
    {
        #if DEBUG
        int fascist = list.Count(p => p.Type == PolicyType.Fascist);
        int liberal  = list.Count(p => p.Type == PolicyType.Liberal);
        Console.WriteLine($"[{label}] Total: {list.Count} | F: {fascist} | L: {liberal}");
        Console.WriteLine($"  [{string.Join(", ", list.Select(p => p.Type == PolicyType.Fascist ? "F" : "L"))}]");
        #endif
    }
}
