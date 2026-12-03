using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    private enum EnemyState
    {
        Wander,
        Chase
    }

    [Header("AI SETTINGS")]
    [SerializeField] private float DetectionRange = 5f;
    [SerializeField] private float WanderRadius = 4f;
    [SerializeField] private float WanderWaitTime = 2f;
    [SerializeField] private float StoppingDistance = 1.2f;

    [Header("COMPONENTS")]
    [SerializeField] private Transform Player;
    private EnemyMovement enemyMovement;
    private EnemyState CurrentState;
    private Vector2 StartingPosition;
    private Vector2 WanderDestination;
    private Collider2D PlayerCollider;
    private Collider2D EnemyCollider;
    private float WanderTimer;

    private void Awake()
{
    enemyMovement = GetComponent<EnemyMovement>();
    EnemyCollider = GetComponent<Collider2D>();
    PlayerCollider = Player.GetComponent<Collider2D>();
    Physics2D.IgnoreCollision(PlayerCollider, EnemyCollider);
    StartingPosition = transform.position;
    CurrentState = EnemyState.Wander;
    SetNewWanderDestination();
}

    private void Update()
    {
        float DistanceToPlayer = Vector2.Distance(transform.position,Player.position);
        if (DistanceToPlayer <= DetectionRange)
        {
            CurrentState = EnemyState.Chase;
        }
        else
        {
            CurrentState = EnemyState.Wander;
        }
        switch (CurrentState)
        {
            case EnemyState.Wander:
                Wander();
                break;

            case EnemyState.Chase:
                Chase();
                break;
        }
    }

    private void Wander()
    {
        Vector2 Direction = WanderDestination - (Vector2)transform.position;
        if (Direction.magnitude < 0.2f)
        {
            enemyMovement.Move(Vector2.zero);
            WanderTimer += Time.deltaTime;
            if (WanderTimer >= WanderWaitTime)
            {
                SetNewWanderDestination();
            }
        }
        else
        {
            enemyMovement.Move(Direction);
        }
    }

    private void Chase()
{
    Vector2 Direction = (Vector2)Player.position - (Vector2)transform.position;
    if (Direction.magnitude <= StoppingDistance)
    {
        enemyMovement.Move(Vector2.zero);
    }
    else
    {
        enemyMovement.Move(Direction);
    }
}

    private void SetNewWanderDestination()
    {
        WanderDestination = StartingPosition + Random.insideUnitCircle * WanderRadius;
        WanderTimer = 0;
    }
}