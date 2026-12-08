using UnityEngine;

public class DamageAudio : MonoBehaviour
{
    [SerializeField] private AudioClip damageClip;

    private AudioSource audio;
    private DamageReceived damage;

    private void Awake()
    {
        audio = GetComponent<AudioSource>();
        damage = GetComponent<DamageReceived>();
    }

    private void OnEnable()
    {
        damage.OnDamageSound += DamageAudioClip;
    }

    private void OnDisable()
    {
        damage.OnDamageSound -= DamageAudioClip;
    }

    private void DamageAudioClip() 
    {
        audio.PlayOneShot(damageClip, 1f);
    }
}
