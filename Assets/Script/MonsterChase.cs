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

    [Header("Repeated pause at the start")]
    [Tooltip("Optional. If empty, use the monster's original spawn position.")]
    public Transform startWaitPoint;

    [Min(0f)]
    public float startPointWaitSeconds = 3f;

    [Min(0.1f)]
    public float startPointRadius = 1f;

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

    private Vector3 originalStartPosition;
    private bool initialPauseStarted;
    private bool waitingAtStart;
    private bool leftStartArea;
    private float startWaitUntil;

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
        originalStartPosition = transform.position;
        patrolIndex = FindClosestWaypoint();

        if (!agent.isOnNavMesh)
        {
            Debug.LogError(
                "Monster is not standing on the NavMesh.",
                this);
        }
    }

    private void Update()
    {
        if (player == null ||
            !agent.isActiveAndEnabled ||
            !agent.isOnNavMesh)
        {
            SetRunning(false);
            return;
        }

        if (!initialPauseStarted)
        {
            initialPauseStarted = true;
            BeginStartPause();
        }

        if (waitingAtStart)
        {
            SetRunning(false);

            if (Time.time < startWaitUntil)
                return;

            FinishStartPause();
        }

        CheckReturnToStart();

        if (waitingAtStart)
            return;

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

    private Vector3 GetStartPosition()
    {
        return startWaitPoint != null
            ? startWaitPoint.position
            : originalStartPosition;
    }

    private void CheckReturnToStart()
    {
        Vector3 difference =
            transform.position - GetStartPosition();

        difference.y = 0f;

        float distance = difference.magnitude;
        float radius = Mathf.Max(0.1f, startPointRadius);

        // Re-arm the pause after leaving the starting area.
        if (distance > radius + 0.15f)
        {
            leftStartArea = true;
            return;
        }

        // Every new return to the starting area triggers a pause.
        if (leftStartArea && distance <= radius)
            BeginStartPause();
    }

    private void BeginStartPause()
    {
        leftStartArea = false;

        float duration = Mathf.Max(0f, startPointWaitSeconds);

        if (duration <= 0f)
            return;

        waitingAtStart = true;
        startWaitUntil = Time.time + duration;

        blockedByDoor = false;
        movingToBlockedPoint = false;
        patrolMoving = false;

        agent.isStopped = true;
        agent.ResetPath();
        agent.velocity = Vector3.zero;

        SetRunning(false);
    }

    private void FinishStartPause()
    {
        waitingAtStart = false;

        blockedByDoor = false;
        movingToBlockedPoint = false;
        patrolMoving = false;

        agent.isStopped = false;
        agent.stoppingDistance = stopDistance;

        nextRepathTime = Time.time;
    }

    private void CheckPathToPlayer()
    {
        bool pathFound = NavMesh.CalculatePath(
            transform.position,
            player.position,
            NavMesh.AllAreas,
            playerPath);

        bool playerIsReachable =
            pathFound &&
            playerPath.status == NavMeshPathStatus.PathComplete;

        if (playerIsReachable)
        {
            blockedByDoor = false;
            movingToBlockedPoint = false;
            patrolMoving = false;

            agent.isStopped = false;
            agent.stoppingDistance = stopDistance;
            agent.SetPath(playerPath);

            return;
        }

        if (!blockedByDoor)
        {
            blockedByDoor = true;
            movingToBlockedPoint = false;
            patrolMoving = false;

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

            Transform point = corridorWaypoints[patrolIndex];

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

                if (agent.SetDestination(hit.position))
                {
                    patrolMoving = true;
                    return;
                }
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

        if (running && movement.sqrMagnitude > 0.0001f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(movement) *
                Quaternion.Euler(0f, modelTurnOffset, 0f);

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                720f * Time.deltaTime);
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

            float distance = Vector3.Distance(
                transform.position,
                corridorWaypoints[i].position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closest = i;
            }
        }

        return closest;
    }
}