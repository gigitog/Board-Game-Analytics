using System;
using System.Runtime.CompilerServices;
using SH.GameLogic.Game;

public static class ConsoleWriter
{
    /*

    level 0 = game

    level 1 = setup / round / result

    level 2 = election / legislative / executive

    level 3 = detailed actions
    */
    public static bool IsEnabled { get; set; } = true;
    public static bool UseUnicodeTree { get; set; } = true;

    public static void Log(
        object self,
        string message,
        int level = 0,
        [CallerMemberName] string methodName = "")
    {
        if (!IsEnabled) return;

        string className = self.GetType().Name;
        Info($"[{className}.{methodName}] {message}", level);
    }

    public static void Important(
        object self,
        string message,
        int level = 0,
        [CallerMemberName] string methodName = "")
    {
        string className = self.GetType().Name;
        Important($"[{className}.{methodName}] {message}", level);
    }

    public static void Important(
        string className,
        string message,
        int level = 0,
        [CallerMemberName] string methodName = "")
    {
        Important($"[{className}.{methodName}] {message}", level);
    }

    public static void Important(string message, int level = 0)
    {
        WriteColored("[*]", ConsoleColor.Magenta, message, level, ignoreIsEnabled: true);
    }

    public static void Info(string message, int level = 0)
    {
        WriteColored("[i]", ConsoleColor.Cyan, message, level);
    }

    public static void Warning(string message, int level = 0)
    {
        WriteColored("[!!!]", ConsoleColor.Yellow, message, level);
    }

    public static void Error(string message, int level = 0)
    {
        WriteColored("[ERROR]", ConsoleColor.Red, message, level, ignoreIsEnabled: true);
    }

    public static void Success(string message, int level = 0)
    {
        WriteColored("[+]", ConsoleColor.Green, message, level);
    }

    public static void Section(string message, int level = 0)
    {
        WriteColored("├──", ConsoleColor.Blue, message, level);
    }

    public static void Separator()
    {
        if (!IsEnabled) return;
        Console.WriteLine(new string('-', 60));
    }

    public static void ImportantSeparator()
    {
        Console.WriteLine(new string('=', 60));
    }

    public static void RoundStart(int gameId, int round, int presidentId)
    {
        Section($"Round {round} (Game {gameId}, President=P{presidentId})", 1);
    }

    public static void ElectionResult(int presidentId, int chancellorId, bool elected, int electionFailures)
    {
        if (elected)
            Success($"Election: President=P{presidentId}, Chancellor=P{chancellorId}, Tracker={electionFailures}", 3);
        else
            Warning($"Election failed: President=P{presidentId}, Chancellor=P{chancellorId}, Tracker={electionFailures}", 3);
    }

    public static void ChaosTriggered()
    {
        Warning("Chaos triggered: top policy enacted automatically", 3);
    }
// Legislative
    public static void DrawCards(List<Policy> cards)
    {
        Info($"Cards drawn: {string.Join(", ", cards.Select(c => c.Type == PolicyType.Fascist ? "F" : "L"))}", 3);
    }
// Legislative Result
    public static void PolicyEnacted(string policy, int liberalPolicies, int fascistPolicies)
    {
        Info($"Policy enacted: {policy} | Liberal={liberalPolicies}, Fascist={fascistPolicies}", 3);
    }
// Executive
    public static void ExecutiveAction(string powerName, int presidentId, int? targetId = null)
    {
        Info($"Executive action: {powerName}, President=P{presidentId}, Target={(targetId.HasValue ? $"P{targetId}" : "-")}", 3);
    }

    public static void PlayerExecuted(int playerId)
    {
        Warning($"Player executed: P{playerId}", 3);
    }

    public static void InvestigationResult(int presidentId, int targetId, string party)
    {
        Info($"Investigation: President=P{presidentId}, Target=P{targetId}, Party={party}", 3);
    }

    public static void GameStateSnapshot(int gameId, int round, int liberalPolicies, int fascistPolicies, int electionFailures)
    {
        Info($"State: Game={gameId}, Round={round}, Lib={liberalPolicies}, Fas={fascistPolicies}, Tracker={electionFailures}", 2);
    }

    public static void GameResult(int gameId, string winner, string reason, int rounds)
    {
        Important($"Game={gameId}, Winner={winner}, Reason={reason}, Rounds={rounds}", 0);
    }

    private static void WriteColored(string symbol, ConsoleColor color, string message, int level = 0, bool ignoreIsEnabled = false)
    {
        if (!ignoreIsEnabled && !IsEnabled) return;

        string indent = BuildIndent(level);

        var oldColor = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.Write($"{indent}{symbol} ");
        Console.ForegroundColor = oldColor;
        Console.WriteLine(message);
    }

    private static string BuildIndent(int level)
    {
        if (level <= 0) return "";

        if (UseUnicodeTree)
        {
            return new string(' ', 0) + string.Concat(System.Linq.Enumerable.Repeat("│  ", level));
        }

        return string.Concat(System.Linq.Enumerable.Repeat("|  ", level));
    }
}