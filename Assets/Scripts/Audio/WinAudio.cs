using UnityEngine;

public class WinAudio : MonoBehaviour
{
    [SerializeField] private AudioClip winClip;

    private AudioSource audio;
    private BattleManager manager;

    private void Awake()
    {
        manager = GetComponent<BattleManager>();
        audio = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        manager.OnWinnerSound += WinAudioClip;
    }

    private void OnDisable()
    {
        manager.OnWinnerSound -= WinAudioClip;
    }

    private void WinAudioClip() 
    {
        audio.PlayOneShot(winClip, 1f);
    }
}
