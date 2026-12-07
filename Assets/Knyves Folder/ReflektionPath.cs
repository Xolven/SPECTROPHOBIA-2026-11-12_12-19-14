using Pathfinding;
using System.Collections;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using static Unity.U2D.Physics.PhysicsShape;

[RequireComponent(typeof(IAstarAI), typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public class ReflektionPath : MonoBehaviour
{
    public enum State
    {
        Wander, Chase, Alerted
    }
    [SerializeField] private LayerMask stair;
    public State currentState;
    private GameObject player;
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
    private BoxCollider2D coll;
    public float wait;
    public float _climbspeed;

    [SerializeField] private ContactFilter2D contactFilter;

    private bool StairUp()
    {
        return Physics2D.BoxCast(coll.bounds.center, coll.bounds.size, 0f, Vector2.up, contactFilter, 0.1f)[0];
    }
    private bool StairDown()
    {
        return Physics2D.BoxCast(coll.bounds.center, coll.bounds.size, 0f, Vector2.down, contactFilter, 0.1f)[0];
    }
    private bool StairLeft()
    {
        return Physics2D.BoxCast(coll.bounds.center, coll.bounds.size, 0f, Vector2.left, contactFilter, 0.1f)[0];
    }
    private bool StairRight()
    {
        return Physics2D.BoxCast(coll.bounds.center, coll.bounds.size, 0f, Vector2.right, contactFilter, 0.1f)[0];
    }

    public IAstarAI AI;
    private Rigidbody2D Rb;

    private void Wander()
    {

        if (Vector2.Distance(transform.position, CurrentWanderPos.transform.position) < distanceToGoal)
        {
            CurrentWanderPos = wandwe[Random.Range(0, wandwe.Length)];
            AI.destination = CurrentWanderPos.transform.position;
        }


        AI.maxSpeed = WalkSpeed;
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
        coll = GetComponent<BoxCollider2D>();

        player = GameObject.FindGameObjectWithTag("Player");
        
        CurrentWanderPos = wandwe[Random.Range(0, wandwe.Length)];
        AI.destination = CurrentWanderPos.transform.position;
    }
    private void Start()
    {
        
    }
    //enter
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Stairs"))
        {
            Debug.Log("goodplease");
            stop();
        }
    }

    private IEnumerator stop()
    {
        yield return new WaitForSeconds(wait);
        if (StairRight() && StairLeft())
        {
            WalkSpeed = 0f;
            Debug.Log("please let me go i want to see my family its been a year");
        }
    }
    //stay
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Stairs"))
        {
            Debug.Log("SAVE ME");
            if (StairRight() && StairLeft())
            {
                WalkSpeed = 0f;
                Debug.Log("E");
            }
        }
    }
    //leave
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Stairs"))
        {
            Debug.Log("aiagvuydsgbavdbvuysgdvujb");
        }
    }

    void Update()
    {
        currentState = GetState();

       
        if (currentState == State.Wander)
        {
            Wander();
            Maxdistance = 10;
        }
        else if (currentState == State.Chase)
        {
            Chase();
            Maxdistance = 20;
        }
        else if (currentState == State.Alerted)
        {
            Alerted();
            Maxdistance = 15;
        }


        if (AI is not null && AI.hasPath)
        {
            Rb.linearVelocityX = Mathf.Sign(AI.destination.x - AI.position.x) * AI.maxSpeed;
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
        if (StairRight() && StairLeft())
        {
            
        }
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

        if (coll != null)
        {
            Gizmos.DrawWireCube(coll.bounds.center + Vector3.up * 0.1f, coll.bounds.size);
            Gizmos.DrawWireCube(coll.bounds.center + Vector3.down * 0.1f, coll.bounds.size);
            Gizmos.DrawWireCube(coll.bounds.center + Vector3.left * 0.1f, coll.bounds.size);
            Gizmos.DrawWireCube(coll.bounds.center + Vector3.right * 0.1f, coll.bounds.size);
        }
    }
}
