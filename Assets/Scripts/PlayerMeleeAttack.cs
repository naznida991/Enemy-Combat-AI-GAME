using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMeleeAttack : MonoBehaviour
{
    public int damage = 20;
    public float attackRange = 2.2f;
    public float attackCooldown = 0.65f;
    [Range(-1f, 1f)] public float minimumFacingDot = 0f;

    public static event Action<string> AttackResult;

    private float nextAttackTime;
    private PlayerHealth health;

    void Awake()
    {
        health = GetComponent<PlayerHealth>();
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;
        Keyboard kb = Keyboard.current;
        if (kb == null || !kb.fKey.wasPressedThisFrame) return;
        if (health != null && health.IsDead) return;

        if (Time.time < nextAttackTime)
        {
            if (AttackResult != null) AttackResult("Attack cooling down...");
            return;
        }
        nextAttackTime = Time.time + attackCooldown;

        EnemyHealth best = null;
        float bestDist = float.MaxValue;
        foreach (EnemyHealth e in EnemyHealth.All)
        {
            if (e == null || e.IsDead) continue;
            Vector3 to = e.transform.position - transform.position;
            to.y = 0f;
            float d = to.magnitude;
            if (d > attackRange) continue;
            float dot = d < 0.01f ? 1f : Vector3.Dot(transform.forward, to / d);
            if (dot < minimumFacingDot) continue;
            if (d < bestDist) { bestDist = d; best = e; }
        }

        if (best != null)
        {
            best.TakeDamage(damage);
            if (AttackResult != null) AttackResult("HIT! Guardian -" + damage);
        }
        else
        {
            if (AttackResult != null) AttackResult("MISS! Get close and face the Guardian");
        }
    }
}
