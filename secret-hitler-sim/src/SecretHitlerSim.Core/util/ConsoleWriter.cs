using System;
using System.Runtime.CompilerServices;
public static class ConsoleWriter
{

    public static bool IsEnabled { get; set; } = true;
    public static void Log(
        object self,
        string message,
        [CallerMemberName] string methodName = "")
    {
        if (!IsEnabled) return;
        string className = self.GetType().Name;
        Info($"[{className}.{methodName}] {message}");
    }


    // Important are always printed, regardless of IsEnabled, to ensure critical information is visible even in large simulations
    public static void Important(
        object self,
        string message,
        [CallerMemberName] string methodName = "")
    {
        string className = self.GetType().Name;
        Info($"[{className}.{methodName}] {message}");
    }


    public static void Important(
        string className,
        string message,
        [CallerMemberName] string methodName = "")
    {
        Info($"[{className}.{methodName}] {message}");
    }

    public static void ImportantSeparator()
    {
        Console.WriteLine(new string('-', 60));
    }

    // Helpful methods

    public static void Info(string message)
    {
        Console.WriteLine($"[INFO] {message}");
    }

    public static void Warning(string message)
    {
        Console.WriteLine($"[WARN] {message}");
    }

    public static void Error(string message)
    {
        Console.WriteLine($"[ERROR] {message}");
    }

    public static void Separator()
    {
        if (!IsEnabled) return;
        Console.WriteLine(new string('-', 60));
    }

    

    public static void RoundStart(int gameId, int round, int presidentId)
    {
        WriteColored("#", ConsoleColor.Blue, $"[ROUND] Game={gameId}, Round={round}, President=P{presidentId}");
        
    }

    public static void ElectionResult(int presidentId, int chancellorId, bool elected, int electionFailures)
    {
        Console.WriteLine(
            $"[ELECTION] President=P{presidentId}, Chancellor=P{chancellorId}, " +
            $"Elected={elected}, Tracker={electionFailures}");
    }

    public static void ChaosTriggered()
    {
        Console.WriteLine("[CHAOS] 3 failed governments. Top policy is enacted automatically.");
    }

    public static void PolicyEnacted(string policy, int liberalPolicies, int fascistPolicies)
    {
        Console.WriteLine(
            $"[POLICY] Enacted={policy}, LiberalTrack={liberalPolicies}, FascistTrack={fascistPolicies}");
    }

    public static void ExecutiveAction(string powerName, int presidentId, int? targetId = null)
    {
        Console.WriteLine(
            $"[POWER] President=P{presidentId}, Power={powerName}, Target={(targetId.HasValue ? $"P{targetId}" : "-")}");
    }

    public static void PlayerExecuted(int playerId)
    {
        Console.WriteLine($"[EXECUTION] Player P{playerId} was executed.");
    }

    public static void InvestigationResult(int presidentId, int targetId, string party)
    {
        Console.WriteLine($"[INVESTIGATE] President=P{presidentId}, Target=P{targetId}, Party={party}");
    }

    public static void GameStateSnapshot(
        int gameId,
        int round,
        int liberalPolicies,
        int fascistPolicies,
        int electionFailures)
    {
        Console.WriteLine(
            $"[STATE] Game={gameId}, Round={round}, Lib={liberalPolicies}, Fas={fascistPolicies}, Tracker={electionFailures}");
    }

    public static void GameResult(int gameId, string winner, string reason, int rounds)
    {
        Console.WriteLine(
            $"[RESULT] Game={gameId}, Winner={winner}, Reason={reason}, Rounds={rounds}");
    }

    private static void WriteColored(string symbol, ConsoleColor color, string message)
    {
        if (!IsEnabled) return;

        var oldColor = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.Write($"{symbol} ");
        Console.ForegroundColor = oldColor;
        Console.WriteLine(message);
    }
}