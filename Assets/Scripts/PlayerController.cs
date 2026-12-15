using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float speed = 7f;
    [SerializeField] float jumpForce = 13f;
    [SerializeField] float coyoteTime = 0.1f;   // Margen para saltar tras salir del borde
    [SerializeField] float jumpBuffer = 0.1f;   // Margen si pulsas antes de tocar el suelo
    [SerializeField] LayerMask groundLayer;

    Animator an;
    Rigidbody2D rb;
    BoxCollider2D col;
    SpriteRenderer sr;
    InputAction moveAction;
    InputAction jumpAction;

    float moveInput;
    float coyoteTimer;
    float bufferTimer;
    bool cutJump;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<BoxCollider2D>();
        sr = GetComponent<SpriteRenderer>();
        an = GetComponent<Animator>();

        moveAction = InputSystem.actions.FindAction("Player/Move");
        jumpAction = InputSystem.actions.FindAction("Player/Jump");

        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
    }

    void Update()
    {
        float x = moveAction.ReadValue<Vector2>().x;
        if (Mathf.Abs(x) > 0.2f)
        {

            an.SetBool("IsMoving", true);
            moveInput = Mathf.Sign(x);
        }
        else
        {
            an.SetBool("IsMoving", false);
            moveInput = 0f;
        }

        if (moveInput != 0f) sr.flipX = moveInput < 0f;

        if (jumpAction.WasPressedThisFrame())
        {
            bufferTimer = jumpBuffer;
        }
        else
        {
            bufferTimer = bufferTimer - Time.deltaTime;
        }

        if (jumpAction.WasReleasedThisFrame()) cutJump = true;   // Salto corto si sueltas pronto
    }

    void FixedUpdate()
    {
        if (IsGrounded() && rb.linearVelocity.y <= 0.01f)
        {
            coyoteTimer = coyoteTime;
        }
        else
        {
            coyoteTimer = coyoteTimer - Time.fixedDeltaTime;
        }

        Vector2 v = rb.linearVelocity;
        v.x = moveInput * speed;

        if (bufferTimer > 0f && coyoteTimer > 0f)
        {
            v.y = jumpForce;
            bufferTimer = 0f;
            coyoteTimer = 0f;
        }
        else if (cutJump && v.y > 0f)
        {
            v.y = v.y * 0.5f;
        }

        cutJump = false;
        rb.linearVelocity = v;
    }

    /*Forma con solo RayCast (Tiene el problema que solo detecta el centro)
    bool IsGrounded()
    {
        return Physics2D.Raycast(transform.position, Vector2.down, 0.55f, groundLayer);
    }
    */

    bool IsGrounded()
    {
        Bounds b = col.bounds;
        return Physics2D.BoxCast(b.center, new Vector2(b.size.x * 0.9f, b.size.y),
                                 0f, Vector2.down, 0.08f, groundLayer);
    }

    public void Respawn(Vector2 position)
    {
        rb.linearVelocity = Vector2.zero;
        rb.position = position;
        transform.position = position;
    }
}
