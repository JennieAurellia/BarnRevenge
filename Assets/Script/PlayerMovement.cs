using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private EntityPlayer entityPlayer;

    private Rigidbody2D rb;
    private PlayerInteraction interaction;
    private Vector2 input;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (entityPlayer == null) entityPlayer = GetComponent<EntityPlayer>();
        interaction = GetComponent<PlayerInteraction>();
    }

    private void Update()
    {
        bool canMove = Time.timeScale != 0f
                       && !entityPlayer.IsDead
                       && (interaction == null || !interaction.IsBusy);

        input = canMove ? ReadInput() : Vector2.zero;
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = input * entityPlayer.MoveSpeed;
    }

    private Vector2 ReadInput()
    {
#if ENABLE_INPUT_SYSTEM
        var k = Keyboard.current;
        if (k == null) return Vector2.zero;

        float x = ((k.dKey.isPressed || k.rightArrowKey.isPressed) ? 1f : 0f)
                - ((k.aKey.isPressed || k.leftArrowKey.isPressed) ? 1f : 0f);
        float y = ((k.wKey.isPressed || k.upArrowKey.isPressed) ? 1f : 0f)
                - ((k.sKey.isPressed || k.downArrowKey.isPressed) ? 1f : 0f);
        return new Vector2(x, y).normalized;
#else
        return new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;
#endif
    }
}