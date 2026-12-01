using UnityEngine;
using NUnit.Framework;

public class TrapTests
{
    [Test]
    public void PlayerEntering_PlayerTargetedTrap_ReducesHealthByOne()
    {
        Trap trap = new Trap();
        PlayerMovement playerMovement = new PlayerMovement();
        trap.HandleCharacterEntered(playerMovement, TrapTargetType.Player);
        Assert.AreEqual(-1, playerMovement.Health);
    }

    [Test]
    public void PlayerEntering_EnemyTargetedTrap_DoesNotReduce()
    {
        Trap trap = new Trap();
        PlayerMovement playerMovement = new PlayerMovement();
        trap.HandleCharacterEntered(playerMovement, TrapTargetType.NPC);
        Assert.AreEqual(0, playerMovement.Health);
    }
}
