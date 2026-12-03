using System;
using System.Collections;
using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    [SerializeField] private int maxRespawns;
    [SerializeField] private int respawnDuration;
    [SerializeField] private Transform respawnPoint;

    private PlayerHealth respawn;
    private Rigidbody2D body;
    private bool isRespawInProces;

    public event Action OnRespawn;
    public event Action OnOutRespawn;
    public event Action OnRespawnMoveLock;

    private void Awake()
    {
        respawn = GetComponent<PlayerHealth>();
        body = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        respawn.OnPlayerRespawn += HandleRespanPlayer;
    }

    private void OnDisable()
    {
        respawn.OnPlayerRespawn -= HandleRespanPlayer;
    }

    private void HandleRespanPlayer()
    {
        if (isRespawInProces) return;
        maxRespawns = maxRespawns - 1;

        OnRespawn?.Invoke();
        OnRespawnMoveLock?.Invoke();
        StartCoroutine(RespawnProces());

        if (maxRespawns <= 0)
        {
            OnOutRespawn?.Invoke();
        }
    }

    IEnumerator RespawnProces() 
    {
        isRespawInProces = true;
        body.gravityScale = 0f;

        yield return new WaitForSeconds(respawnDuration);

        transform.position = respawnPoint.position;
        body.gravityScale = 1f;
        isRespawInProces = false;
    }
}
