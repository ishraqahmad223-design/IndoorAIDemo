
using UnityEngine;
using UnityEngine.AI;

public class EnemyPatrolChase : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Transform[] patrolPoints;

    [Header("Movement")]
    public float patrolSpeed = 2f;
    public float chaseSpeed = 4f;
    public float patrolWaitTime = 2f;

    [Header("Detection")]
    public float detectionRange = 4f;
    public float losePlayerRange = 8f;

    private NavMeshAgent agent;
    private Animator animator;

    private int currentPoint = 0;
    private float waitTimer = 0f;
    private bool isChasing = false;
    private bool waiting = false;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();

        if (agent == null)
        {
            Debug.LogError("Enemy NavMeshAgent missing!");
            enabled = false;
            return;
        }

        if (player == null || patrolPoints == null ||
            patrolPoints.Length == 0)
        {
            Debug.LogError("Assign Player and Patrol Points!");
            enabled = false;
            return;
        }

        agent.speed = patrolSpeed;
        agent.isStopped = false;

        GoToNextPoint();
    }

    void Update()
    {
        if (agent == null || player == null)
            return;

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        // START CHASING
        if (!isChasing && distance <= detectionRange)
        {
            isChasing = true;
            waiting = false;
            agent.isStopped = false;
            agent.speed = chaseSpeed;
        }

        // STOP CHASING AND RETURN TO PATROL
        if (isChasing && distance > losePlayerRange)
        {
            isChasing = false;
            agent.speed = patrolSpeed;
            GoToNextPoint();
        }

        if (isChasing)
        {
            agent.isStopped = false;
            agent.SetDestination(player.position);
        }
        else
        {
            Patrol();
        }

        // ANIMATION
        if (animator != null)
        {
            animator.SetFloat(
                "Speed",
                agent.velocity.magnitude,
                0.1f,
                Time.deltaTime
            );
        }
    }

    void Patrol()
    {
        if (waiting)
        {
            waitTimer += Time.deltaTime;

            if (waitTimer >= patrolWaitTime)
            {
                waiting = false;
                GoToNextPoint();
            }

            return;
        }

        if (!agent.pathPending &&
            agent.remainingDistance <= agent.stoppingDistance + 0.1f)
        {
            waiting = true;
            waitTimer = 0f;
        }
    }

    void GoToNextPoint()
    {
        if (patrolPoints.Length == 0)
            return;

        agent.isStopped = false;

        agent.SetDestination(
            patrolPoints[currentPoint].position
        );

        currentPoint++;

        if (currentPoint >= patrolPoints.Length)
            currentPoint = 0;
    }
}
