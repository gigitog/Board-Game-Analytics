using SH.GameLogic.Game;
public class PolicyDeck
{
    private Stack<Policy> drawPile;
    private List<Policy> discardPile;
    public int TotalLiberal
    { 
        get => 
            drawPile.Count(p => p.Type == PolicyType.Liberal) 
            + discardPile.Count(p => p.Type == PolicyType.Liberal); 
    }
    public int TotalFascist 
    { 
        get => 
            drawPile.Count(p => p.Type == PolicyType.Fascist) 
            + discardPile.Count(p => p.Type == PolicyType.Fascist); 
    }

    private int seed;
    public int RemainingCount => drawPile.Count;

    public PolicyDeck(int seed, byte liberalCount = 11, byte fascistCount = 6)
    {
        ConsoleWriter.Log(this, $"Initializing PolicyDeck with seed {seed}, L: {liberalCount}, F: {fascistCount}");
        this.seed = seed;
        InitializeDeck(liberalCount, fascistCount);
        discardPile = new List<Policy>();
    }

    private void InitializeDeck(byte liberalCount, byte fascistCount)
    {
        var policies = new List<Policy>();
        for (int i = 0; i < liberalCount; i++)
            policies.Add(new Policy(PolicyType.Fascist));
        for (int i = 0; i < fascistCount; i++)
            policies.Add(new Policy(PolicyType.Liberal));

        Shuffle(policies);                    // Перемешать List
        // Shuffle(policies);                    // Перемешать List
        // Shuffle(policies);                    // Перемешать List
        drawPile = new Stack<Policy>(policies); // Stack берёт последний элемент как Top
    }

    // Fisher-Yates shuffle
    private void Shuffle(List<Policy> unshuffled)
    {
        // LogDeck(unshuffled, "Before Shuffle"); 
        var random = new Random(seed);
        var shuffled = new List<Policy>();
        for (int i = unshuffled.Count; i > 0; i--)
        {
            // LogDeck(unshuffled, $"UNSHUFFLED, Step {unshuffled.Count - i + 1}");
            int j = random.Next(i);
            Policy selected = unshuffled[j];
            shuffled.Add(selected);
            unshuffled.RemoveAt(j);
            // LogDeck(shuffled, $"SHUFFLED, Step {unshuffled.Count - i + 1}");
            // (unshuffled[i], unshuffled[j]) = (unshuffled[j], unshuffled[i]);
        }
        // LogDeck(unshuffled, "SHOULD BE EMPTY");
        unshuffled.AddRange(shuffled); // Остаток (если есть) добавляем в конец
        LogDeck(unshuffled, "After Shuffle");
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
        ConsoleWriter.Log(this,$"[{label}] Total: {list.Count} | F: {fascist} | L: {liberal}");
        ConsoleWriter.Log(this,$"  [{string.Join(", ", list.Select(p => p.Type == PolicyType.Fascist ? "F" : "L"))}]");
        #endif
    }
}
