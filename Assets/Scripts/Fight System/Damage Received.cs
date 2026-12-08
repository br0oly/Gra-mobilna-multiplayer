using System;
using System.Collections;
using UnityEngine;

public class DamageReceived : MonoBehaviour
{
    [SerializeField] private int armor = 5;
    [SerializeField] private float damageCooldown;
    [SerializeField] private PlayerAttack damage;

    private bool isAttackHit = false;
    private int finalDamage;
    private int fatalDamage = 100;
    private PlayerHealth health;

    public event Action OnHitBack;
    public event Action OnDamageSound;
    private void OnEnable()
    {
        damage.OnAttackHit += HandleDamageReceived;
    }

    private void OnDisable()
    {
        damage.OnAttackHit -= HandleDamageReceived;
    }

    private void Awake()
    {
        health = GetComponent<PlayerHealth>();
    }
    private void HandleDamageReceived(int amount)
    {
        OnHitBack?.Invoke();
        OnDamageSound?.Invoke();
        if (!isAttackHit)
        {
            finalDamage = Mathf.Max(1, amount - armor);
            health.TakeDamage(finalDamage);

            isAttackHit = true;
            StartCoroutine(StartDamageCooldown());
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Damage")) 
        {
            health.TakeDamage(fatalDamage);
        }
    }

    IEnumerator StartDamageCooldown() 
    {
        yield return new WaitForSecondsRealtime(damageCooldown);
        isAttackHit = false;
    }
}
