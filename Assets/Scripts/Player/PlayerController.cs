using UnityEngine;
using Fusion;
using Fusion.Addons.Physics;

public class PlayerController : NetworkBehaviour
{
    private Rigidbody2D rb;

    //Movement
    [Header("Movement")]
    [SerializeField]
    private float moveSpeed = 6;
    private float InputDeadZone = 0.1f;


    //Flip
    [Header("Sprite")]
    [SerializeField]
    private Transform sprite;
    [Networked] private NetworkBool IsFacingRightNet { get; set; }


    //Jump
    [Header("Jump")]
    [SerializeField]
    private float jumpForce = 12f;
    [SerializeField]
    private Vector2 groundCheckOffset = new(0, 0.5f);
    [SerializeField]
    private Vector2 groundCheckSize = new(0.5f, 0.1f);
    [SerializeField]
    private LayerMask groundLayer;
    private bool groundedLocal;
    private bool jumpPressedPrev;

    public override void Spawned()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.interpolation = RigidbodyInterpolation2D.None;
        if (Object.HasStateAuthority)
        {
            IsFacingRightNet = true;
        }
    }
    public override void FixedUpdateNetwork()
    {
        if (!GetInput<PlayerInputData>(out var input)) return;

        CheckGroundedState();
        ApplyMove(input);
        ApplyJump(input);
        UpdateFacingVisual(input);
    }

    public override void Render()
    {
        ApplyFacingVisual();
    }

    //Move
    private void ApplyMove(PlayerInputData input)
    {
        float maxSpeed = moveSpeed;
        rb.linearVelocity = new Vector2(input.MoveX * maxSpeed, rb.linearVelocity.y);
    }

    //Flip
    private void UpdateFacingVisual(PlayerInputData input)
    {
        if (input.MoveX >  InputDeadZone)
        {
            IsFacingRightNet = true;
        } 
        else if (input.MoveX < -InputDeadZone)
        {
            IsFacingRightNet = false;
        }
    }
        private void ApplyFacingVisual()
    {
        if (!sprite) return;
        float dir = IsFacingRightNet ? 1f : -1f;
        Vector3 s = sprite.localScale;
        s.x = Mathf.Abs(s.x) * dir;
        sprite.localScale = s;
    }

    //Check Ground
    private void CheckGroundedState()
    {
        groundedLocal = false;
        Vector2 pos = (Vector2)transform.position + groundCheckOffset;
        Collider2D hit = Runner.GetPhysicsScene2D().OverlapBox(pos, groundCheckSize, 0, groundLayer);
        if (!hit || hit.attachedRigidbody == rb)
        {
            return;
        }
        groundedLocal = true;
    }

    //Jump
    private void ApplyJump(PlayerInputData input)
    {
        bool justPressed = input.JumpPressed && !jumpPressedPrev;
        jumpPressedPrev = input.JumpPressed;
        if (justPressed && groundedLocal)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            groundedLocal = false;
        }
    }

    //Debug
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position + (Vector3)groundCheckOffset, groundCheckSize);
    }
}
