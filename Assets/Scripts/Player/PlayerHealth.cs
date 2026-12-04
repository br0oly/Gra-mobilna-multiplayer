using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxHealth;
    [SerializeField] private int currentHealth;

    private bool realDeath = false;

    private DamageReceived damage;
    private PlayerRespawn respawn;

    public event Action<int, int> OnHealthChanged;
    public event Action OnPlayerLiving;
    public event Action OnPlayerDie;
    public event Action OnPlayerRespawn;


    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;

    private void OnEnable()
    {
        damage.OnDamageReceived += TakeDamage;
        respawn.OnRespawn += HandleRespawnPlayer;
        respawn.OnOutRespawn += OutRespawn;
    }

    private void OnDisable()
    {
        damage.OnDamageReceived -= TakeDamage;
    }
    private void Awake()
    {
        damage = GetComponent<DamageReceived>();
        currentHealth = maxHealth;
    }
    private void Start()
    {
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        OnPlayerLiving?.Invoke();
    }

    private void TakeDamage(int amount)
    {
        if (currentHealth <= 0) return;

        currentHealth = Math.Max(0, currentHealth - amount);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        if (currentHealth == 0)
        {
            if (realDeath) 
            {
                realDeath = false;
                Die();
                return;
            }
            OnPlayerRespawn?.Invoke();
        }
    }

    private void HandleRespawnPlayer() 
    {
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    private void OutRespawn() 
    {
        realDeath = true;
    }
    private void Die()
    {
        OnPlayerDie?.Invoke();
    }

}
