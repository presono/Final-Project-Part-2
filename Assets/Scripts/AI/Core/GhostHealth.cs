using System;
using UnityEngine;

public class GhostHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private float maxHealth = 100f;

    public float CurrentHealth { get; private set; }
    public float MaxHealth => maxHealth;
    public float HealthPercent => maxHealth > 0f ? CurrentHealth / maxHealth : 0f;
    public bool IsDead => CurrentHealth <= 0f;
    public bool NeedsHealing => !IsDead && CurrentHealth < maxHealth;

    public event Action<float> OnDamaged;
    public event Action OnDied;

    // initialize starting ghost health
    private void Awake()
    {
        CurrentHealth = maxHealth;
    }

    // apply damage and check death
    public void TakeHit(float amount, Vector3 hitPoint, Vector3 hitNormal, float knockbackForce = 6f)
    {
        if (IsDead) return;

        CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
        OnDamaged?.Invoke(amount);

        if (CurrentHealth <= 0f)
            OnDied?.Invoke();
    }

    // restore ghost health up to max
    public void Heal(float amount)
    {
        if (IsDead || amount <= 0f) return;
        CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
    }

    // reset health to full
    public void ResetHealth()
    {
        CurrentHealth = maxHealth;
    }
}