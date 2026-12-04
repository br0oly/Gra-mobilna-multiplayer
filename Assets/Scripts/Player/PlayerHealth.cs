using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxHealth;
    private int currentHealth;
    private int oldHealth;

    private bool realDeath = false;
    private bool isDeath = false;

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
        respawn.OnRespawn += HandleRespawnPlayer;
        respawn.OnOutRespawn += OutRespawn;
    }

    private void OnDisable()
    {
        respawn.OnRespawn -= HandleRespawnPlayer;
        respawn.OnOutRespawn -= OutRespawn;
    }
    private void Awake()
    {
        damage = GetComponent<DamageReceived>();
        respawn = GetComponent<PlayerRespawn>();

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
            isDeath = true;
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
        isDeath = false;

        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        OnPlayerLiving?.Invoke();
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
