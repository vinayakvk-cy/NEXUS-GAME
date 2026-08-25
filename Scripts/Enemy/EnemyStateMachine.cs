using UnityEngine;

public class EnemyStateMachine : MonoBehaviour
{
    public enum EnemyState
    {
        Idle,
        Chase,
        Attack,
        Defend,
        Retreat
    }

    [Header("State")]
    [SerializeField]
    private EnemyState currentState = EnemyState.Idle;

    [Header("References")]
    [SerializeField]
    private EnemyPerception perception;

    [SerializeField]
    private EnemyCombat combat;

    [Header("Movement")]
    [SerializeField]
    private float chaseSpeed = 5f;

    [SerializeField]
    private float attackRange = 2.5f;

    public EnemyState CurrentState => currentState;

    private void Start()
    {
        if (perception == null)
        {
            perception = GetComponent<EnemyPerception>();
        }

        if (combat == null)
        {
            combat = GetComponent<EnemyCombat>();
        }

        if (perception == null)
        {
            Debug.LogError(
                "EnemyStateMachine: EnemyPerception is missing!"
            );
        }

        if (combat == null)
        {
            Debug.LogError(
                "EnemyStateMachine: EnemyCombat is missing!"
            );
        }
    }

    private void Update()
    {
        if (perception == null)
            return;

        // Check whether Player is detected
        if (!perception.IsPlayerDetected())
        {
            ChangeState(EnemyState.Idle);
            return;
        }

        // Get distance to Player
        float distance =
            perception.GetDistanceToPlayer();
        Debug.Log(
    $"ENEMY DISTANCE → {distance:F2} | ATTACK RANGE → {attackRange:F2}"
);

        // Decide state
        if (distance > attackRange)
        {
            ChangeState(EnemyState.Chase);
        }
        else
        {
            ChangeState(EnemyState.Attack);
        }

        // Execute behavior for current state
        switch (currentState)
        {
            case EnemyState.Idle:
                Idle();
                break;

            case EnemyState.Chase:
                Chase();
                break;

            case EnemyState.Attack:
                Attack();
                break;

            case EnemyState.Defend:
                Defend();
                break;

            case EnemyState.Retreat:
                Retreat();
                break;
        }
    }

    private void Idle()
    {
        // Enemy does nothing while idle.
    }

    private void Chase()
    {
        Transform player =
            perception.GetPlayer();

        if (player == null)
        {
            Debug.LogWarning(
                "EnemyStateMachine: Player reference is missing!"
            );
            return;
        }

        Vector3 direction =
            player.position - transform.position;

        direction.y = 0f;

        if (direction.sqrMagnitude < 0.01f)
            return;

        direction.Normalize();

        transform.position +=
            direction * chaseSpeed * Time.deltaTime;

        transform.LookAt(
            new Vector3(
                player.position.x,
                transform.position.y,
                player.position.z
            )
        );
    }

    private void Attack()
    {
        Transform player =
            perception.GetPlayer();

        if (player == null)
        {
            Debug.Log(
                "ATTACK FAILED → Player not found"
            );
            return;
        }

        if (combat == null)
        {
            Debug.Log(
                "ATTACK FAILED → EnemyCombat reference is NULL"
            );
            return;
        }

        Debug.Log(
            "STATE MACHINE → Calling EnemyCombat.Attack()"
        );

        combat.Attack(player.gameObject);
    }

    private void Defend()
    {
        // Defense behavior will be added later.
    }

    private void Retreat()
    {
        // Retreat behavior will be added later.
    }

    private void ChangeState(EnemyState newState)
    {
        if (currentState == newState)
            return;

        currentState = newState;

        Debug.Log(
            $"ENEMY STATE → {currentState}"
        );
    }
}