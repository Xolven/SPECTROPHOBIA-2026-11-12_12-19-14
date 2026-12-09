using System;
using System.Collections;
using Unity.Cinemachine;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(TrailRenderer))]
public class PlatformerMovement : MonoBehaviour
{
    private bool JumpS;
    [SerializeField] private float movespeed = 5f;
    [SerializeField] private float jumpHeight;
    private Rigidbody2D rb2d;
    private float _Movement;
    private BoxCollider2D coll;
    private bool canDash = true;
    private bool isDashing;
    [SerializeField] private float dashingPower;
    [SerializeField] private float dashingTime;
    [SerializeField] private float dashingCooldown;
    private float direction;
    private bool WallReadyLeft;
    private bool WallReadyRight;
    private bool WallJumping;
    [SerializeField] private float WallJumpSpeed;
    [SerializeField] private float WallJumpTime;
    [SerializeField] private float JumpSHeight;
    [SerializeField] private int ShardCount;
    private bool Staired;
    private Vector2 Mover;

    [SerializeField] private LayerMask jumpableGround;
    [SerializeField] private TrailRenderer trailrenderer;
    [SerializeField] private LayerMask WallLeft;
    private bool NoJumping;
    private bool _TestStair;
    private bool _TestFloor;
    void Awake()
       
    {
        rb2d = GetComponent<Rigidbody2D>();
        coll = GetComponent<BoxCollider2D>();
    }

    private void Start()
    {
        WallJumping = false;
        Staired = false;
    }
    // move
    void Update()
    {
        if (isDashing == true || WallJumping == true || Staired == true)
            return;
        {
            rb2d.linearVelocityX = _Movement;
        }
        if (IsGrounded())
        {
            JumpS = true;
            WallReadyLeft = true;
            WallReadyRight = true;
        }

    }

    //walk
    public void Move(InputAction.CallbackContext ctx)
    {
        Mover = ctx.ReadValue<Vector2>();
        if (Staired == false)
        {
            NormalWalk();
        }
        else
        {
            StairWalk();
        }
        // tracking direction
            if (_Movement < 0)
        {
            direction = -1;
        }
        else if (_Movement > 0)
        {
            direction = 1;
        }
    }
    private void NormalWalk()
    {
        if (ShardCount <= 0)
        {
            _Movement = Mover.x * movespeed / 3;

        }
        else if (ShardCount >= 1)
        {
            _Movement = Mover.x * movespeed;
        }
    }
    //stair walk
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Stairs"))
        {
            rb2d.gravityScale = 0f;
            Staired = true;
           rb2d.linearVelocityY = 0f;
            NoJumping = true;
            _TestStair = true;
        }

        if (collision.gameObject.layer == LayerMask.NameToLayer("Floor"))
        {
            Staired = true;
            rb2d.gravityScale = 0f;
            rb2d.linearVelocityY = 0f;
            _TestFloor = true;
        }

            // Mirror collision
            if (collision.gameObject.layer == LayerMask.NameToLayer("Mirror"))
        {
            ShardCount++;
        }
    }
    // back to stairs
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Stairs"))
        {
            _TestStair = false;
            NoJumping = false;
            if (_TestFloor == true)
            {
                Staired = false;
                rb2d.gravityScale = 3;
                rb2d.linearVelocityY = 0f;
            }
        }
        if (collision.gameObject.layer == LayerMask.NameToLayer("Floor"))
        {
            _TestFloor = false;
            if (_TestStair == true)
            {
                Staired = false;
                rb2d.gravityScale = 3;
                rb2d.linearVelocityY = 0f;
            }
        }
    }
    private void StairWalk()
    {
      if (ShardCount <= 0)
        {
            rb2d.linearVelocity = Mover * movespeed;
            _Movement = Mover.x * movespeed / 3;
        }
        else if (ShardCount >= 1)
        {
            rb2d.linearVelocity = Mover * movespeed;
            _Movement = Mover.x * movespeed;
        }
    }
    // Jump
    public void Jump(InputAction.CallbackContext ctx)
    {
        if (ctx.performed == false || isDashing == true || NoJumping == true)
            return;

        if (IsGrounded() || (Staired == true && NoJumping == false ))
        {
            Jump();
        }
        // double jump
        else if (JumpS == true && ShardCount >= 2 && LeftCling() == false && RightCling() == false)
        {
            DoubleJump();
        }
        // Wall Jump
        else if (ShardCount >= 4)
        {
            StartCoroutine(WallJump());
        }
    }
    //Jump
    private void Jump()
    {
        if (ShardCount < 1)
        {
            rb2d.linearVelocityY = jumpHeight;
        }
        else
        {
            rb2d.linearVelocityY = jumpHeight * 2;
        }
    }
    // Double Jump
    private void DoubleJump()
    {
        rb2d.linearVelocityY = JumpSHeight;
        JumpS = false;
    }
    
    //Wall Jump
    public IEnumerator WallJump()
    {
        if (LeftCling() && WallReadyLeft == true)
        {
            WallJumping = true;
            WallReadyLeft = false;
            WallReadyRight = true;
            rb2d.linearVelocityY = WallJumpSpeed;
            rb2d.linearVelocityX = WallJumpSpeed;
            yield return new WaitForSeconds(WallJumpTime);
            WallJumping = false;
        }
        else if (RightCling() && WallReadyRight == true)
        {
            WallJumping = true;
            WallReadyLeft = true;
            WallReadyRight = false;
            rb2d.linearVelocityY = WallJumpSpeed;
            rb2d.linearVelocityX = -WallJumpSpeed;
            yield return new WaitForSeconds(WallJumpTime);
            WallJumping = false;
        }
    }

    //Regular Jump
    private bool IsGrounded()

        {
            return Physics2D.BoxCast(coll.bounds.center, coll.bounds.size, 0f, Vector2.down, .1f, jumpableGround);
        }


    // wall jump pt 2
    private bool LeftCling()
    {
        return Physics2D.BoxCast(coll.bounds.center, coll.bounds.size, 0f, Vector2.left, .1f, WallLeft);
    }
    private bool RightCling()
    {
        return Physics2D.BoxCast(coll.bounds.center, coll.bounds.size, 0f, Vector2.right, .1f, WallLeft);
    }


    // Dash

    public void Dasher(InputAction.CallbackContext ctx)
    {
        if (canDash == true && (ShardCount >= 3) && Staired == false && NoJumping == false)
        {
            StartCoroutine(Dash());
        }
    }
    private IEnumerator Dash()
    {
        canDash = false;
        isDashing = true;
        float originalGravity = rb2d.gravityScale;
        rb2d.gravityScale = 0f;
        rb2d.linearVelocity = new Vector2(direction * dashingPower, 0f);
        trailrenderer.emitting = true;
        yield return new WaitForSeconds(dashingTime);
        trailrenderer.emitting = false;
        rb2d.gravityScale = originalGravity;
        isDashing = false;
        yield return new WaitForSeconds(dashingCooldown);
        canDash = true;
    }
}
