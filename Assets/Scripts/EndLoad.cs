using UnityEngine;
using UnityEngine.SceneManagement;

public class EndLoad : MonoBehaviour
{
    [SerializeField] private BattleManager battle;

    private bool isActive = false;

    private void OnEnable()
    {
        battle.OnEndLoad += EndMatch;
    }

    private void OnDisable()
    {
        battle.OnEndLoad -= EndMatch;
    }
    void Update()
    {
        if (isActive) 
        {
            LoadScene();
        }
    }

    private void LoadScene() 
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
    private void EndMatch() 
    {
        isActive = true;
    }
}
