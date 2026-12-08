using TMPro;
using UnityEngine;

public class WinnerText : MonoBehaviour
{
    [SerializeField] private BattleManager battle;
    [SerializeField] private TextMeshProUGUI winText;

    private void Awake()
    {
        winText.gameObject.SetActive(false);
    }
    private void OnEnable()
    {
        battle.OnWinnerText += HandleWinnerText;
    }

    private void OnDisable()
    {
        battle.OnWinnerText -= HandleWinnerText;
    }

    private void HandleWinnerText(string name) 
    {
        winText.text = "Zwyciê¿sc¹ Pojedynku zostaje " + name;
        winText.gameObject.SetActive(true);
    }
}
