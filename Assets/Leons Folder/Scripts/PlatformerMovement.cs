using System;
using System.Collections;
using System.Runtime.CompilerServices;
using Unity.Cinemachine;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Analytics;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(TrailRenderer))]
public class PlatformerMovement : MonoBehaviour
{
    private bool JumpS;
    [Header("Walking Variables")]
    [SerializeField] private float movespeed = 5f;
    [SerializeField] private float _Shardwalk;
    [SerializeField] private float _ShardboostPower;
    [SerializeField] private float _ShardboostLength;
    [SerializeField] private float _StairWalkNoshards;
    [SerializeField] private float _StairWalkShards;
    [Header("Jumping Variables")]
    [SerializeField] private float jumpHeight;
    [SerializeField] private float WallJumpSpeed;
    [SerializeField] private float WallJumpTime;
    [SerializeField] private float JumpSHeight;
    [SerializeField] private float _Shardjumphieght;
    [HideInInspector] public Rigidbody2D rb2d;
    private float _Movement;
    private BoxCollider2D coll;
    private bool canDash = true;
    private bool isDashing;
    [Header("Dashing Variables")]
    [SerializeField] private float dashingPower;
    [SerializeField] private float dashingTime;
    [SerializeField] private float dashingCooldown;
    private float direction;
    private bool WallReadyLeft;
    private bool WallReadyRight;
    private bool WallJumping;
    [Header("Testing Varaibles")]
    [SerializeField] private LayerMask jumpableGround;
    [SerializeField] private TrailRenderer trailrenderer;
    [SerializeField] private LayerMask WallLeft;
    [SerializeField] private LayerMask BadGuy;
    [Header("Testing, should be 0 unless testing")]
    public int ShardCount;
    private bool Staired;
    private Vector2 Mover;
    [Header("Testing, when animation is implimented, put at 1.8")]
    [SerializeField] private float _ShardAnimationSpeed;
    private bool _Sharboosted;

    public float FootstepTimer;
    [Header("don't touch this")]
    [HideInInspector] public float currentFootstepTimer;
    private bool _Cutscene;

    public Animator animator;

    public SpriteRenderer sprite;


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
    // touching enemy?
    private bool EnemyTouchableLeft()
    {
        return Physics2D.BoxCast(coll.bounds.center, coll.bounds.size, 0f, Vector2.left, .1f, BadGuy);
    }
    private bool EnemyTouchableRight()
    {
        return Physics2D.BoxCast(coll.bounds.center, coll.bounds.size, 0f, Vector2.right, .1f, BadGuy);
    }
    private bool EnemyTouchableUp()
    {
        return Physics2D.BoxCast(coll.bounds.center, coll.bounds.size, 0f, Vector2.up, .1f, BadGuy);
    }
    private bool EnemyTouchableDown()
    {
        return Physics2D.BoxCast(coll.bounds.center, coll.bounds.size, 0f, Vector2.down, .1f, BadGuy);
    }
    // move
    void Update()
    {
        IsGrounded();
        if (isDashing == true || WallJumping == true || Staired == true || _Cutscene == true)
            return;
        {
            rb2d.linearVelocityX = _Movement;
        }
        if (IsGrounded())
        {
            JumpS = true;
            WallReadyLeft = true;
            WallReadyRight = true;
            if (sprite != null)
            {
                animator.SetBool("isfalling", false);
            }
        }
        else
        {
            if (sprite != null)
            {
                animator.SetBool("isfalling", true);
            }
        }
        if (EnemyTouchableLeft() || EnemyTouchableRight() || EnemyTouchableUp() || EnemyTouchableDown())
        {
            Debug.Log("Kill");
            Destroy(gameObject);
        }
    }
    //walk
    public void Move(InputAction.CallbackContext ctx)
    {
        Mover = ctx.ReadValue<Vector2>();
        if (isDashing == false && _Cutscene == false)
        {
            if (Staired == false)
            {
                NormalWalk();
                if(Mover.x > 0 || Mover.x < 0)
                {
                    if (sprite != null)
                    {
                    animator.SetBool("isrunning", true);
                    }
                }
                else
                {
                    if (sprite != null)
                    {
                        animator.SetBool("isrunning", false);
                    }
                }
                if (sprite != null)
                {
                    animator.SetBool("isdownstairs", false);
                }
                if (sprite != null)
                {
                    animator.SetBool("isupstairs", false);
                }
            }
            else
            {
                StairWalk();
                if (sprite != null)
                {
                    animator.SetBool("isrunning", false);
                }
                }
            // tracking direction
            if (_Movement < 0)
            {
                direction = -1;
                if (sprite!=null)
                {
                sprite.flipX = true;
                }
            }
            else if (_Movement > 0)
            {
                direction = 1;
                if (sprite != null)
                {
                    sprite.flipX = false;
                }
            }
            if (IsGrounded())
            {
                if (sprite != null)
                {
                    animator.SetBool("isfalling", false);
                }
            }
            else
            {
                if (sprite != null)
                {
                    animator.SetBool("isfalling", true);
                }
                }
        }
    }
    private void NormalWalk()
    {
        if (ShardCount <= 0)
        {
            _Movement = Mover.x * movespeed;
        }
        else if (ShardCount >= 1)
        {
            if (_Sharboosted == true)
            {
            _Movement = Mover.x * _Shardwalk * _ShardboostPower;
            }
            else
            {
                _Movement = Mover.x * _Shardwalk;
            }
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
        }

            // Mirror collision
            if (collision.gameObject.layer == LayerMask.NameToLayer("Mirror"))
        {
            ShardCount++;
            animator.SetTrigger("shard");
            StartCoroutine(ShardBoostTimer());
        }
            // winning the game
        if (collision.gameObject.layer == LayerMask.NameToLayer("Portal"))
        {
            if (ShardCount >= 4)
            {
              SceneManager.LoadScene("Win");
                // get winning scene here
            }
        }
    }
    // shard boost timer
    private IEnumerator ShardBoostTimer()
    {
        rb2d.linearVelocityY = 0f;
        rb2d.linearVelocityX = 0f;
        _Movement = 0f;
        _Cutscene = true;
        yield return new WaitForSeconds(_ShardAnimationSpeed);
        _Cutscene = false;
        _Sharboosted = true;
        yield return new WaitForSeconds(_ShardboostLength);
        _Sharboosted = false;
        
    }
    // back to stairs
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Stairs"))
        {

            {
                Staired = false;
                rb2d.gravityScale = 3;
            }
        }
    }
    // on stairs moving
    private void StairWalk()
    {
      if (ShardCount <= 0)
        {
            rb2d.linearVelocity = Mover * _StairWalkNoshards;
            _Movement = Mover.x * movespeed;
        }
        else if (ShardCount >= 1)
        {
            rb2d.linearVelocity = Mover * _StairWalkShards;
            _Movement = Mover.x * movespeed;
        }
     if(Mover.y > 0)
        {
            if (sprite != null)
            {
                animator.SetBool("isupstairs", true);
            }
            if (sprite != null)
            {
                animator.SetBool("isdownstairs", false);
            }
            }
     
     else if (Mover.y < 0)
        {
            if (sprite != null)
            {
                animator.SetBool("isdownstairs", true);
            }
            if (sprite != null)
            {
                animator.SetBool("isupstairs", false);
            }
        }

    }
    // Jump
    public void Jump(InputAction.CallbackContext ctx)
    {
        
        if (ctx.performed == false || isDashing == true || _Cutscene == true)
            return;
        if (IsGrounded() || (Staired == true))
        {
            StartCoroutine(Jump());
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
    private IEnumerator Jump()
    {
        if (ShardCount < 1)
        {

            soundscreeept.Instance?.pjump();

            rb2d.linearVelocityY = jumpHeight;
            yield return new WaitForSeconds(0.25f);
            if (Staired == true)
            {
                rb2d.linearVelocityY = 0f;
            }
        }
        else
        {
            soundscreeept.Instance?.pjump();

            rb2d.linearVelocityY = _Shardjumphieght;
            yield return new WaitForSeconds(0.25f);
            if (Staired == true)
            {
                rb2d.linearVelocityY = 0f;
            }
        }
    }
    // Double Jump
    private void DoubleJump()
    {
        rb2d.linearVelocityY = JumpSHeight;
        JumpS = false;
        soundscreeept.Instance?.pjump();
    }

    //Wall Jump
    public IEnumerator WallJump()
    {
        if (LeftCling() && WallReadyLeft == true)
        {
            soundscreeept.Instance?.pjump();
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
            soundscreeept.Instance?.pjump();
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
    public bool IsGrounded()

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
        if (canDash == true && (ShardCount >= 3) && Staired == false && _Cutscene == false)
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
        _Movement = 0f;
        trailrenderer.emitting = false;
        rb2d.gravityScale = originalGravity;
        isDashing = false;
        yield return new WaitForSeconds(dashingCooldown);
        canDash = true;
    }
}
// fix direction variable
// kill the player