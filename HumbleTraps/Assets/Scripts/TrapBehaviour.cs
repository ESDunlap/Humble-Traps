using UnityEngine;

public class TrapBehaviour : MonoBehaviour
{
    [SerializeField]
    private TrapTargetType trapTargetType;
    [SerializeField]
    private TrapType trapType;

    private Trap trap;
    private void Awake()
    {
        trap = new Trap();
    }

    private void OnTriggerEnter(Collider other)
    {
        var characterMovement = other.GetComponent<IPlayerMovement>();
        trap.HandleCharacterEntered(characterMovement, trapTargetType, trapType);
    }
}

public class Trap
{
    public void HandleCharacterEntered(IPlayerMovement characterMovement, TrapTargetType trapTargetType, TrapType trapType)
    {
        if (trapType == TrapType.Color)
        {
            if (characterMovement.IsPlayer)
            {
                if (trapTargetType == TrapTargetType.Player)
                {
                    characterMovement.colorRed = 1;
                    characterMovement.colorGreen = 0;
                    characterMovement.colorBlue = 0;
                }
            }
            else
            {
                if (trapTargetType == TrapTargetType.NPC)
                {
                    characterMovement.colorRed = 1;
                    characterMovement.colorGreen = 0;
                    characterMovement.colorBlue = 0;
                }
            }
        }
        else if (trapType == TrapType.Damage)
        {
            if (characterMovement.IsPlayer)
            {
                if (trapTargetType == TrapTargetType.Player)
                    characterMovement.Health--;
            }
            else
            {
                if (trapTargetType == TrapTargetType.NPC)
                    characterMovement.Health--;
            }
        }
        if (trapType == TrapType.Jump)
        {
            if (characterMovement.IsPlayer)
            {
                if (trapTargetType == TrapTargetType.Player)
                    characterMovement.playerPush++;
            }
            else
            {
                if (trapTargetType == TrapTargetType.NPC)
                    characterMovement.playerPush++;
            }
        }
    }
}

public enum TrapTargetType { Player, NPC }
public enum TrapType { Color, Damage, Jump}