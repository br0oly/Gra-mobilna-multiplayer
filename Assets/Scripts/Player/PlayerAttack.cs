using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{ 
    [Header("Input")]
    [SerializeField] private InputActionReference attackAction;

    [Header("Attack Range")]
    [SerializeField] private Transform attackPoint;
    [SerializeField] private Vector2 attackRange = new Vector2(1, 1);
    [SerializeField] private LayerMask enemyLayer;

    [Header("Attack Lock")]
    [SerializeField] private float attackLockDuration = 2f;

    [Header("Damge")]
    [SerializeField] private int attackDamage = 25;

    [SerializeField] private BattleManager manager;

    private PlayerHealth health;
    private PlayerDeath death;

    private bool isLive;
    private bool isLockActive = false;
    private bool attackLock = true;

    public event Action<int> OnAttackHit;
    private void Awake()
    {
        death = GetComponent<PlayerDeath>();
        health = GetComponent<PlayerHealth>();
    }
    private void OnEnable()
    {
        health.OnPlayerLiving += IsPlayerLive;
        manager.OnFightStart += BattleStart;
        death.OnPlayerDeath += DeathState;
        manager.OnFightFinish += FinishFight;
    }

    private void OnDisable()
    {
        health.OnPlayerLiving -= IsPlayerLive;
        manager.OnFightStart -= BattleStart;
        death.OnPlayerDeath -= DeathState;
        manager.OnFightFinish -= FinishFight;
    }

    private void Update()
    {
        if (!isLive || attackLock) return;

        if (attackAction.action.WasPressedThisFrame() && !isLockActive) 
        {
            isLockActive = true;
            Attack();
        }
    }

    private void Attack() 
    {
        if (CheckIsPlayerAttackInRange())
        {
            OnAttackHit?.Invoke(attackDamage);
            StartCoroutine(AttackCooldown());
        }
        else
        {
            StartCoroutine(AttackCooldown());
        }
    }
    
    private bool CheckIsPlayerAttackInRange() 
    {
       return Physics2D.OverlapBox(
       attackPoint.position, 
        attackRange,
        0f,
        enemyLayer
       ) != null;
    }

    private void OnDrawGizmos()
    {
        if (attackPoint == null) return;

        Gizmos.color = Color.red;

        Gizmos.DrawWireCube(
            attackPoint.position,
            attackRange
        );
    }
    IEnumerator AttackCooldown() 
    {
        yield return new WaitForSecondsRealtime(attackLockDuration);

        isLockActive = false;
    }
    private void IsPlayerLive()
    {
        isLive = true;
    }
    private void DeathState()
    {
        isLive = false;
    }

    private void BattleStart() 
    {
        attackLock = false;
    }

    private void FinishFight() 
    {
        attackLock = true;
    }
}
