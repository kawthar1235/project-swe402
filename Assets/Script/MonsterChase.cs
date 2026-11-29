

using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class MonsterChase : MonoBehaviour
{
    [Header("Target")]
    public Transform player;

    [Header("Corridor patrol points")]
    public Transform[] corridorWaypoints;

    [Header("Movement")]
    public float speed = 2f;
    public float acceleration = 8f;
    public float stopDistance = 1.5f;
    public float repathInterval = 0.5f;
    public float patrolWaitTime = 1f;

    [Header("Model direction")]
    public float modelTurnOffset = 180f;

    private NavMeshAgent agent;
    private Animator animator;
    private NavMeshPath playerPath;

    private bool blockedByDoor;
    private bool movingToBlockedPoint;
    private bool patrolMoving;

    private int patrolIndex;
    private float nextRepathTime;
    private float patrolWaitUntil;

  
    private void Awake()
{
    agent = GetComponent<NavMeshAgent>();
    animator = GetComponentInChildren<Animator>();
    playerPath = new NavMeshPath();

    agent.updatePosition = true;
    agent.updateRotation = false;

    agent.speed = speed;
    agent.acceleration = acceleration;
    agent.stoppingDistance = stopDistance;
    if (animator != null)
    animator.applyRootMotion = false;
}

    private void Start()
    {
        if (!agent.isOnNavMesh)
        {
            Debug.LogError(
                "Monster is not standing on the NavMesh.",
                this);
        }

        patrolIndex = FindClosestWaypoint();
    }

    private void Update()
    {
        if (player == null || !agent.isOnNavMesh)
        {
            SetRunning(false);
            return;
        }

        if (Time.time >= nextRepathTime)
        {
            nextRepathTime =
                Time.time + Mathf.Max(repathInterval, 0.1f);

            CheckPathToPlayer();
        }

        if (blockedByDoor)
            HandleBlockedMode();

        UpdateRotationAndAnimation();
    }

    private void CheckPathToPlayer()
    {
        bool pathFound = NavMesh.CalculatePath(
            transform.position,
            player.position,
            NavMesh.AllAreas,
            playerPath
        );

        bool playerIsReachable =
            pathFound &&
            playerPath.status == NavMeshPathStatus.PathComplete;

        if (playerIsReachable)
        {
            // The door is open or the player is in the corridor.
            blockedByDoor = false;
            movingToBlockedPoint = false;
            patrolMoving = false;

            agent.isStopped = false;
            agent.stoppingDistance = stopDistance;
            agent.SetPath(playerPath);

            return;
        }

        // The player is behind a wall or closed door.
        if (!blockedByDoor)
        {
            blockedByDoor = true;
            movingToBlockedPoint = false;
            patrolMoving = false;

            // Move as close as possible to the closed door.
            agent.isStopped = false;
            agent.stoppingDistance = 0f;

            if (pathFound && playerPath.corners.Length > 0)
            {
                agent.SetPath(playerPath);
                movingToBlockedPoint = true;
            }
            else
            {
                patrolWaitUntil = Time.time;
            }
        }
    }

    private void HandleBlockedMode()
    {
        if (movingToBlockedPoint && HasReachedDestination())
        {
            movingToBlockedPoint = false;
            patrolWaitUntil = Time.time + patrolWaitTime;
        }

        if (patrolMoving && HasReachedDestination())
        {
            patrolMoving = false;
            patrolWaitUntil = Time.time + patrolWaitTime;
        }

        if (!movingToBlockedPoint &&
            !patrolMoving &&
            Time.time >= patrolWaitUntil)
        {
            MoveToNextPatrolPoint();
        }
    }

    private void MoveToNextPatrolPoint()
    {
        if (corridorWaypoints == null ||
            corridorWaypoints.Length == 0)
        {
            agent.isStopped = true;
            return;
        }

        for (int i = 0; i < corridorWaypoints.Length; i++)
        {
            patrolIndex =
                (patrolIndex + 1) % corridorWaypoints.Length;

            Transform point =
                corridorWaypoints[patrolIndex];

            if (point == null)
                continue;

            if (NavMesh.SamplePosition(
                point.position,
                out NavMeshHit hit,
                1f,
                NavMesh.AllAreas))
            {
                agent.stoppingDistance = 0.1f;
                agent.isStopped = false;
                agent.SetDestination(hit.position);

                patrolMoving = true;
                return;
            }
        }

        agent.isStopped = true;
    }

    private bool HasReachedDestination()
    {
        if (agent.pathPending)
            return false;

        return !agent.hasPath ||
               agent.remainingDistance <= 0.25f;
    }

    private void UpdateRotationAndAnimation()
{
    Vector3 movement = agent.desiredVelocity;

    if (movement.sqrMagnitude < 0.01f)
        movement = agent.velocity;

    movement.y = 0f;

    bool running =
        !agent.isStopped &&
        (
            agent.velocity.sqrMagnitude > 0.01f ||
            agent.desiredVelocity.sqrMagnitude > 0.01f
        );

    if (running)
    {
        Quaternion targetRotation =
            Quaternion.LookRotation(movement) *
            Quaternion.Euler(
                0f,
                modelTurnOffset,
                0f
            );

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            720f * Time.deltaTime
        );
    }

    SetRunning(running);
}

    private void SetRunning(bool running)
    {
        if (animator != null)
            animator.SetBool("IsRunning", running);
    }

    private int FindClosestWaypoint()
    {
        int closest = 0;
        float closestDistance = float.MaxValue;

        if (corridorWaypoints == null)
            return closest;

        for (int i = 0; i < corridorWaypoints.Length; i++)
        {
            if (corridorWaypoints[i] == null)
                continue;

            float distance =
                Vector3.Distance(
                    transform.position,
                    corridorWaypoints[i].position
                );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closest = i;
            }
        }

        return closest;
    }

    
}