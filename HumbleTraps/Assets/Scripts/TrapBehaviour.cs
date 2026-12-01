using UnityEngine;

public class TrapBehaviour : MonoBehaviour
{
    [SerializeField]
    private TrapTargetType trapType;

    private Trap trap;
    private void Awake()
    {
        trap = new Trap();
    }

    private void OnTriggerEnter(Collider other)
    {
        var characterMovement = other.GetComponent<IPlayerMovement>();
        trap.HandleCharacterEntered(characterMovement, trapType);
    }
}

public class Trap
{
    public void HandleCharacterEntered(IPlayerMovement characterMovement, TrapTargetType trapType)
    {
        if (characterMovement.IsPlayer)
        {
            if (trapType == TrapTargetType.Player)
                characterMovement.Health--;
        }
        else
        {
            if (trapType == TrapTargetType.NPC)
                characterMovement.Health--;
        }
    }
}

public enum TrapTargetType { Player, NPC }