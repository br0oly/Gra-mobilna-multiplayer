using System.Collections;
using TMPro;
using UnityEngine;

public class RoundStart : MonoBehaviour
{
    [SerializeField] private BattleManager battle;
    [SerializeField] private TextMeshProUGUI roundStartText;

    private float roundTextDuration = 1f;

    private void Awake()
    {
        roundStartText.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        battle.OnFightStart += StartRoundText;
    }

    private void OnDisable()
    {
        battle.OnFightStart -= StartRoundText;
    }

    private void StartRoundText() 
    {
        roundStartText.text = "Start Round";
        roundStartText.gameObject.SetActive(true);
        StartCoroutine(TextDuration());
    }

    IEnumerator TextDuration() 
    {
        yield return new WaitForSecondsRealtime(roundTextDuration);
        roundStartText.gameObject.SetActive(false);
    }
}
