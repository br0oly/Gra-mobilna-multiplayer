using TMPro;
using UnityEngine;

public class WinnerText : MonoBehaviour
{
    [SerializeField] private BattleManager manager;
    [SerializeField] private TextMeshProUGUI winText;

    private void Awake()
    {
        winText.gameObject.SetActive(false);
    }
    private void OnEnable()
    {
        manager.OnWinnerText += HandleWinnerText;
    }

    private void OnDisable()
    {
        manager.OnWinnerText -= HandleWinnerText;
    }

    private void HandleWinnerText(string name) 
    {
        winText.text = "Zwyciê¿sc¹ Pojedynku zostaje " + name;
        winText.gameObject.SetActive(true);
    }
}
