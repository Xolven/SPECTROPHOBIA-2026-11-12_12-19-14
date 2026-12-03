using Pathfinding;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(IAstarAI), typeof(Rigidbody2D))]
public class ReflektionPath : MonoBehaviour
{
    public enum State
    {
        Wander, Chase, Alerted
    }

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

        player = GameObject.FindGameObjectWithTag("Player");
        
        CurrentWanderPos = wandwe[Random.Range(0, wandwe.Length)];
        AI.destination = CurrentWanderPos.transform.position;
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
