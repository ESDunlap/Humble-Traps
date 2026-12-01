using UnityEngine;

public class PlayerMovement : MonoBehaviour, IPlayerMovement
{
    private CharacterController characterController;

    [SerializeField]
    private bool isPlayer = true;
    public bool IsPlayer => isPlayer;

    public int Health { get; set; }

    public float playerPush { get; set; }

    public float colorRed { get; set; }
    public float colorGreen { get; set; }
    public float colorBlue { get; set; }

    private Renderer rend;
    void Awake()
    {
        rend = GetComponent<Renderer>();
        characterController = GetComponent<CharacterController>();
        colorRed = rend.material.color.r;
        colorGreen = rend.material.color.g;
        colorBlue = rend.material.color.b;
    }

    void FixedUpdate()
    {
        float horizontal = Input.GetAxis("Horizontal") * 0.1f;
        float vertical = Input.GetAxis("Vertical") * 0.1f;
        characterController.Move(new Vector3(horizontal, playerPush, vertical));
        playerPush = 0;
        rend.material.color = new Color(colorRed, colorGreen, colorBlue);
    }
}
