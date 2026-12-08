using System;
using System.Collections;
using UnityEngine;

public enum FightArena 
{
    Waiting,
    Fight,
    RoundFinished,
    MatchFinished
}
public class BattleManager : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerA;
    [SerializeField] private PlayerHealth playerB;
    [SerializeField] private Vector3 playerAStartPos;
    [SerializeField] private Vector3 playerBStartPos;
    [SerializeField] private int playerAWins;
    [SerializeField] private int playerBWins;

    private int winsToFinish = 3;
    private float resetDuration = 3f;

    public event Action OnFightStart;
    public event Action OnFightFinish;
    public event Action OnResetFight;
    public event Action<string> OnWinnerText;
    public event Action OnEndLoad;
    public event Action OnWinnerSound;

    public FightArena CurrentState { get; private set; } = FightArena.Waiting;

    private void Awake()
    {
        playerAStartPos = playerA.transform.position;
        playerBStartPos = playerB.transform.position;

        CurrentState = FightArena.Waiting;
    }
    private void OnEnable()
    {
        playerA.OnPlayerDie += HandlePlayerADeath;
        playerB.OnPlayerDie += HandlePlayerBDeath;
    }

    private void Start()
    {
        StartFight();
    }
    private void OnDisable()
    {
        playerA.OnPlayerDie -= HandlePlayerADeath;
        playerB.OnPlayerDie -= HandlePlayerBDeath;
    }

    private void Update()
    {
        if (CurrentState == FightArena.RoundFinished)
        {
            ResetRound();
        }

        if (CurrentState == FightArena.MatchFinished) 
        {
            StartCoroutine(LoadEndMenu());
        }
    }
    private void StartFight() 
    {
        CurrentState = FightArena.Fight;
        OnFightStart?.Invoke();
    }
    private void HandlePlayerADeath() 
    {
        if (CurrentState != FightArena.Fight) return;

        playerBWins = playerBWins + 1;
        OnFightFinish?.Invoke();

        if (playerBWins >= winsToFinish)
        {
            CurrentState = FightArena.MatchFinished;
            FinishFight("Player B");
        }
        else
        {
            CurrentState = FightArena.RoundFinished;
        }
    }

    private void HandlePlayerBDeath() 
    {
        if (CurrentState != FightArena.Fight) return;

        playerAWins = playerAWins + 1;
        OnFightFinish?.Invoke();

        if (playerAWins >= winsToFinish)
        {
            CurrentState = FightArena.MatchFinished;
            FinishFight("Player A");
        }
        else
        {
            CurrentState = FightArena.RoundFinished;
        }
    }

    private void ResetRound()
    {
        if (CurrentState != FightArena.RoundFinished) return;

        playerA.transform.position = playerAStartPos;
        playerB.transform.position = playerBStartPos;

        playerA.ResetHealth();
        playerB.ResetHealth();

        CurrentState = FightArena.Waiting;
        OnResetFight?.Invoke();

        StartCoroutine(RoundResetDuration());
    }
    private void FinishFight(string name)
    {
        OnWinnerText?.Invoke(name);
        OnWinnerSound?.Invoke();
    }

    IEnumerator RoundResetDuration() 
    {
        yield return new WaitForSecondsRealtime(resetDuration);

        StartFight();
    }

    IEnumerator LoadEndMenu() 
    {
        yield return new WaitForSecondsRealtime(5f);

        OnEndLoad?.Invoke();
    }
}