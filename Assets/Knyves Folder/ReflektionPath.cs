using Pathfinding;
using System.Collections;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using static Unity.U2D.Physics.PhysicsShape;

[RequireComponent(typeof(IAstarAI), typeof(Rigidbody2D))]
[RequireComponent(typeof(CapsuleCollider2D))]
public class ReflektionPath : MonoBehaviour
{
    public enum State
    {
        Wander, Chase, Alerted
    }
    [SerializeField] private LayerMask stair;
    public State currentState;
    public GameObject player;
    public float Maxdistance;
    public float distanceToGoal;
    public LayerMask blockinglayer;
    public GameObject[] wandwe;
    public GameObject CurrentWanderPos;
    public float RunSpeed;
    public float WalkSpeed;
    public float AlertSpeed;
    public float Intrest;
    private float interestTimer;
    private Collider2D coll;
    public float wait;
    public float _climbspeed;
    [SerializeField] private float _DeathAnimTime;

    public IAstarAI AI;
    private Rigidbody2D Rb;
    private Animator Anim;

    public Collider2D currentStairs;
    [SerializeField] private LayerMask _PlayerKiller;
   [SerializeField] private bool _TestNoKill;
    private SpriteRenderer Rend;
    [SerializeField] private GameObject _Refelection;
     private void Wander()
    {

        if (Vector2.Distance(transform.position, CurrentWanderPos.transform.position) < distanceToGoal)
        {
            CurrentWanderPos = wandwe[Random.Range(0, wandwe.Length)];
            AI.destination = CurrentWanderPos.transform.position;
        }


        AI.maxSpeed = WalkSpeed;
    }
    // lose the game
    private bool PlayerTouchableDown()

    {
        return Physics2D.BoxCast(coll.bounds.center, coll.bounds.size, 0f, Vector2.down, .1f, _PlayerKiller);
    }
    private bool PlayerTouchableRight()

    {
        return Physics2D.BoxCast(coll.bounds.center, coll.bounds.size, 0f, Vector2.right, .1f, _PlayerKiller);
    }
    private bool PlayerTouchableLeft()

    {
        return Physics2D.BoxCast(coll.bounds.center, coll.bounds.size, 0f, Vector2.left, .1f, _PlayerKiller);
    }
    private bool PlayerTouchableUp()

    {
        return Physics2D.BoxCast(coll.bounds.center, coll.bounds.size, 0f, Vector2.up, .1f, _PlayerKiller);
    }
    private void Chase()
    {
        AI.maxSpeed = RunSpeed;
        AI.destination = player.transform.position;
    }

    private void Alerted()
    {
        if (Vector2.Distance(transform.position, CurrentWanderPos.transform.position) < distanceToGoal)
        {
            CurrentWanderPos = wandwe[Random.Range(0, wandwe.Length)];
            AI.destination = CurrentWanderPos.transform.position;

            currentState = State.Wander;
        }

        AI.maxSpeed = AlertSpeed;
        AI.destination = CurrentWanderPos.transform.position;
    }

    void Awake()
    {
        AI = GetComponent<IAstarAI>();
        Rb = GetComponent<Rigidbody2D>();
        coll = GetComponent<Collider2D>();

        player = GameObject.FindGameObjectWithTag("Player");
        
        CurrentWanderPos = wandwe[Random.Range(0, wandwe.Length)];
        AI.destination = CurrentWanderPos.transform.position;
        Anim = GetComponentInChildren<Animator>();
        Rend = GetComponentInChildren<SpriteRenderer>();
    }
    private void Start()
    {
        
    }

    void Update()
    {
        currentState = GetState();
        // lose the game pt 2
        if (PlayerTouchableDown() || PlayerTouchableLeft() || PlayerTouchableRight() || PlayerTouchableUp())
        {
            if (_TestNoKill == false)
            {
                Anim.SetBool("DIE", true);
                FindAnyObjectByType<Camera>().target = _Refelection;
                Destroy(player);
                StartCoroutine(DeathTimer());
            }
            else if (_TestNoKill == true)
            {
                Anim.SetBool("DIE", true);
            }
        }

       
        if (currentState == State.Wander)
        {
            Wander();
            Maxdistance = 10;
        }
        else if (currentState == State.Chase)
        {
            Chase();
            Maxdistance = 18;
        }
        else if (currentState == State.Alerted)
        {
            Alerted();
            Maxdistance = 12;
        }


        if (AI is not null && AI.hasPath)
        {
            Rb.linearVelocityX = Mathf.Sign(AI.destination.x - AI.position.x) * AI.maxSpeed;
            if (Rb.linearVelocityX < 0)
            {
                Rend.flipX = true;
            }
            else if (Rb.linearVelocityX > 0)
            {
                Rend.flipX = false;
            }
        }

        if (ShouldTrackPlayer())
        {
            interestTimer = Intrest;
        }
        else if (interestTimer >= 0)
        {
            interestTimer -= Time.deltaTime;
        }
        if (interestTimer <= 0)
        {
            AI.destination = CurrentWanderPos.transform.position;
        }

        if (currentStairs)
        {
            Rb.linearVelocityX = (Mathf.Sign(AI.destination.x - AI.position.x) * AI.maxSpeed) * 0.5f;
            Rb.linearVelocityY = Mathf.Lerp(Rb.linearVelocityY, ((AI.destination.y > coll.bounds.min.y) ? AI.maxSpeed : -AI.maxSpeed) * 1.5f, Time.deltaTime * 5);
        }
    }

    private IEnumerator DeathTimer()
    {
        AlertSpeed = 0f;
        WalkSpeed = 0f;
        RunSpeed = 0f;
        yield return new WaitForSeconds(_DeathAnimTime);
        SceneManager.LoadScene("death");
    }

    private bool ShouldTrackPlayer()
    {
        return Vector2.Distance(transform.position, player.transform.position) < Maxdistance
            && !Physics2D.Linecast(transform.position, player.transform.position, blockinglayer);
    }

    private State GetState()
    {
        if (interestTimer <= 0 && !ShouldTrackPlayer())
        {
            if (currentState != State.Alerted && Vector2.Distance(transform.position, CurrentWanderPos.transform.position) < distanceToGoal)
                return State.Wander;
            else if (currentState == State.Chase)
                return State.Wander;
            else
                return currentState;
        }

        return State.Chase;
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(transform.position, Maxdistance);

        if (player && currentState == State.Chase)
        {
            Gizmos.DrawLine(AI.position, AI.steeringTarget);
        }

        if (AI is not null)
        {
            Gizmos.DrawWireSphere(AI.destination, distanceToGoal);
        }

    }
}
