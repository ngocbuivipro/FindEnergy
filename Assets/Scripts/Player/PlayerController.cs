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
        ApplyMove(input);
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
        else if (input.MoveX < InputDeadZone)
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
}
