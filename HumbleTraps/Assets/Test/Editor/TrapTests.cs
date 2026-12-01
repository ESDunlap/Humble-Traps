using UnityEngine;
using NUnit.Framework;

public class TrapTests
{
    [Test]
    public void PlayerEntering_PlayerTargetedTrap_DamageTrap_ReducesHealthByOne()
    {
        Trap trap = new Trap();
        PlayerMovement playerMovement = new PlayerMovement();
        trap.HandleCharacterEntered(playerMovement, TrapTargetType.Player, TrapType.Damage);
        Assert.AreEqual(-1, playerMovement.Health);
    }

    [Test]
    public void PlayerEntering_EnemyTargetedTrap_DamageTrap_DoesNotTrigger()
    {
        Trap trap = new Trap();
        PlayerMovement playerMovement = new PlayerMovement();
        trap.HandleCharacterEntered(playerMovement, TrapTargetType.NPC, TrapType.Damage);
        Assert.AreEqual(0, playerMovement.Health);
    }

    [Test]
    public void PlayerEntering_PlayerTargetedTrap_JumpTrap_TriggersMoveUp()
    {
        Trap trap = new Trap();
        PlayerMovement playerMovement = new PlayerMovement();
        trap.HandleCharacterEntered(playerMovement, TrapTargetType.Player, TrapType.Jump);
        Assert.Greater(playerMovement.playerPush, 0);
    }

    [Test]
    public void PlayerEntering_NPCTargetedTrap_JumpTrap_DoesNotTrigger()
    {
        Trap trap = new Trap();
        PlayerMovement playerMovement = new PlayerMovement();
        trap.HandleCharacterEntered(playerMovement, TrapTargetType.NPC, TrapType.Jump);
        Assert.AreEqual(playerMovement.playerPush, 0);
    }

    [Test]
    public void PlayerEntering_PlayerTargetedTrap_ColorTrap_ChangesToRed()
    {
        Trap trap = new Trap();
        PlayerMovement playerMovement = new PlayerMovement();
        trap.HandleCharacterEntered(playerMovement, TrapTargetType.Player, TrapType.Color);
        Assert.AreEqual(new Color(playerMovement.colorRed, playerMovement.colorBlue, playerMovement.colorGreen, 1), Color.red);
    }

    [Test]
    public void PlayerEntering_NPCTargetedTrap_ColorTrap_DoesNotTrigger()
    {
        Trap trap = new Trap();
        PlayerMovement playerMovement = new PlayerMovement();
        trap.HandleCharacterEntered(playerMovement, TrapTargetType.NPC, TrapType.Color);
        Assert.AreNotEqual(new Color(playerMovement.colorRed, playerMovement.colorBlue, playerMovement.colorGreen, 1), Color.red);
    }
}
