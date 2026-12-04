using UnityEngine;

public enum EnemyState { Patrol, Chase, Attack, Dead }

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(EnemyHealth))]
public class EnemyCombatAI : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Transform[] patrolPoints;

    [Header("Movement")]
    public float patrolSpeed = 1.8f;
    public float chaseSpeed = 3.2f;
    public float turnSpeed = 8f;
    public float gravity = -20f;
    public float waypointTolerance = 0.35f;

    [Header("Detection / Combat")]
    public float detectionRange = 7f;
    public float escapeRange = 10f;
    public float attackRange = 1.8f;
    public int attackDamage = 10;
    public float attackCooldown = 1.2f;

    public EnemyState CurrentState { get; private set; }

    private CharacterController cc;
    private EnemyHealth health;
    private PlayerHealth playerHealth;
    private int patrolIndex;
    private float verticalVelocity;
    private float nextAttackTime;

    void Awake()
    {
        cc = GetComponent<CharacterController>();
        health = GetComponent<EnemyHealth>();
        CurrentState = EnemyState.Patrol;
    }

    void Start()
    {
        if (player != null) playerHealth = player.GetComponent<PlayerHealth>();
    }

    void Update()
    {
        if (Time.deltaTime <= 0f) return;

        if (health.IsDead)
        {
            CurrentState = EnemyState.Dead;
            return;
        }

        Vector3 horizontal = Vector3.zero;
        bool playerDead = playerHealth != null && playerHealth.IsDead;
        float dist = float.MaxValue;
        if (player != null) dist = FlatDistance(player.position);

        if (!playerDead)
        {
            switch (CurrentState)
            {
                case EnemyState.Patrol:
                    if (player != null && dist <= detectionRange)
                    {
                        CurrentState = EnemyState.Chase;
                        break;
                    }
                    if (patrolPoints != null && patrolPoints.Length > 0 && patrolPoints[patrolIndex] != null)
                    {
                        Vector3 target = patrolPoints[patrolIndex].position;
                        if (FlatDistance(target) <= waypointTolerance)
                            patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
                        else
                            horizontal = DirectionTo(target) * patrolSpeed;
                    }
                    break;

                case EnemyState.Chase:
                    if (player == null || dist > escapeRange)
                    {
                        CurrentState = EnemyState.Patrol;
                    }
                    else if (dist <= attackRange)
                    {
                        CurrentState = EnemyState.Attack;
                        nextAttackTime = Mathf.Max(nextAttackTime, Time.time + 0.4f);
                    }
                    else
                    {
                        horizontal = DirectionTo(player.position) * chaseSpeed;
                    }
                    break;

                case EnemyState.Attack:
                    if (dist > attackRange + 0.3f)
                    {
                        CurrentState = EnemyState.Chase;
                    }
                    else
                    {
                        FaceDirection(DirectionTo(player.position));
                        if (Time.time >= nextAttackTime)
                        {
                            if (playerHealth != null) playerHealth.TakeDamage(attackDamage);
                            nextAttackTime = Time.time + attackCooldown;
                        }
                    }
                    break;
            }
        }

        if (horizontal.sqrMagnitude > 0.0001f) FaceDirection(horizontal.normalized);

        if (cc.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
        verticalVelocity += gravity * Time.deltaTime;

        cc.Move((horizontal + Vector3.up * verticalVelocity) * Time.deltaTime);
    }

    private float FlatDistance(Vector3 worldPos)
    {
        Vector3 d = worldPos - transform.position;
        d.y = 0f;
        return d.magnitude;
    }

    private Vector3 DirectionTo(Vector3 worldPos)
    {
        Vector3 d = worldPos - transform.position;
        d.y = 0f;
        return d.sqrMagnitude < 0.0001f ? Vector3.zero : d.normalized;
    }

    private void FaceDirection(Vector3 dir)
    {
        if (dir.sqrMagnitude < 0.0001f) return;
        Quaternion target = Quaternion.LookRotation(dir, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, target, turnSpeed * Time.deltaTime);
    }
}
