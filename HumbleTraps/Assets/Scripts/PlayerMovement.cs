using UnityEngine;

public class PlayerMovement : MonoBehaviour, IPlayerMovement
{
    private CharacterController characterController;

    [SerializeField]
    private bool isPlayer = true;
    public bool IsPlayer => isPlayer;

    public int Health { get; set; }

    void Awake()
    {
        characterController = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        float horizontal = Input.GetAxis("Horizontal") * 0.1f;
        float vertical = Input.GetAxis("Vertical") * 0.1f;
        characterController.Move(new Vector3(horizontal, 0, vertical));
    }
}
