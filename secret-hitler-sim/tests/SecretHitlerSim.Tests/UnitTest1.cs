using SecretHitlerSim.Core.Game;
using Xunit;

namespace SecretHitlerSim.Tests;

public sealed class SmokeTests
{
    [Fact]
    public void GameEngine_CanBeCreated()
    {
        var engine = new GameEngine();
        Assert.NotNull(engine);
    }
}