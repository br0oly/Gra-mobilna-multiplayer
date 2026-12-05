using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxHealth;
    private int currentHealth;
    private int oldHealth;

    private bool isDeath = false;

    public event Action<int, int> OnHealthChanged;
    public event Action OnPlayerLiving;
    public event Action OnPlayerDie;


    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;

    private void Awake()
    {
        maxHealth = Math.Max(1, maxHealth);
        currentHealth = maxHealth;
    }
    private void Start()
    {
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        OnPlayerLiving?.Invoke();
    }

    public void TakeDamage(int amount)
    {
        if (currentHealth <= 0 || amount <= 0 || isDeath) return;

        oldHealth = currentHealth;

        currentHealth = Math.Max(0, currentHealth - amount);

        if (currentHealth == oldHealth) return;
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        if (currentHealth == 0)
        {
            Die();   
        }
    }
    private void Die()
    {
        OnPlayerDie?.Invoke();
    }

    public void ResetHealth()
    {
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        OnPlayerLiving?.Invoke();
    }
}
