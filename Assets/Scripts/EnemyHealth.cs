using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public static readonly List<EnemyHealth> All = new List<EnemyHealth>();

    public int maxHealth = 60;
    public int CurrentHealth { get; private set; }
    public bool IsDead { get { return CurrentHealth <= 0; } }

    void Awake()
    {
        CurrentHealth = maxHealth;
    }

    void OnEnable()
    {
        if (!All.Contains(this)) All.Add(this);
    }

    void OnDisable()
    {
        All.Remove(this);
    }

    public void TakeDamage(int amount)
    {
        if (IsDead || amount <= 0) return;
        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
    }
}
