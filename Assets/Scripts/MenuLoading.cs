using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuLoading : MonoBehaviour
{
    public void ButtonPlayPressed() 
    {
        LoadScene();
    }
    public void ButtonQuitGamePressed() 
    {
        Application.Quit();
    }

    public void ButtonRealodPressed() 
    {
        RealodScene();
    }

    private void RealodScene() 
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
    }
    private void LoadScene() 
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}
