using UnityEngine;
using Fusion;
using Fusion.Addons.Physics;

public class PlayerController : NetworkBehaviour
{
    //Component
    private Rigidbody2D rb;
    private Animator animator;


    //Movement
    [Header("Movement")]
    [SerializeField]
    private float moveSpeed = 6;
    private float InputDeadZone = 0.1f;


    //Flip
    [Header("Sprite")]
    [SerializeField]
    private Transform sprite;

    //Network Variables
    [Networked] private NetworkBool IsFacingRightNet { get; set; }
    [Networked] private float SpeedNet { get; set; }
    [Networked] private NetworkBool IsGroundedNet { get; set; }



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


    //Animation
    private static readonly int AnimIsGrounded = Animator.StringToHash("IsGrounded");
    private static readonly int AnimSpeed = Animator.StringToHash("Speed");

    //Sort
    private const int LocalPlayerSortOrder = 10;
    private const int RemotePlayerSortOrder = 5;

    public override void Spawned()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>();
        rb.interpolation = RigidbodyInterpolation2D.None;
        if (Object.HasStateAuthority)
        {
            IsFacingRightNet = true;
        }
        if (Object.HasInputAuthority)
        {
            var cam = Camera.main?.GetComponent<CameraFollow>();
            if (cam) cam.SetTarget(transform);
        }
        var sr = GetComponentInChildren<SpriteRenderer>();
        if (sr != null)
        {
            sr.sortingOrder = Object.HasInputAuthority ? LocalPlayerSortOrder : RemotePlayerSortOrder;
        }
    }
    public override void FixedUpdateNetwork()
    {
        if (!GetInput<PlayerInputData>(out var input)) return;

        CheckGroundedState();
        ApplyMove(input);
        ApplyJump(input);
        UpdateFacingVisual(input);
        IsGroundedNet = groundedLocal;
        SpeedNet = Mathf.Abs(input.MoveX);
    }

    public override void Render()
    {
        ApplyFacingVisual();
        UpdateAnimation();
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


    //Animation
    private void UpdateAnimation()
    {
        if (!animator) return;
        animator.SetBool(AnimIsGrounded, IsGroundedNet);
        animator.SetFloat(AnimSpeed, SpeedNet);
    }


    //Debug
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position + (Vector3)groundCheckOffset, groundCheckSize);
    }
}
