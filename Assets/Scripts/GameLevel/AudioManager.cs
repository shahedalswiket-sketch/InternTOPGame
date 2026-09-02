using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Player SFX")]
    public AudioClip shootClip;
    public AudioClip hitClip;
    public AudioClip footstepClip;

    [Header("Enemy SFX")]
    public AudioClip enemyDeathClip;

    [Header("World SFX")]
    public AudioClip trapTriggerClip;

    [Header("UI SFX")]
    public AudioClip uiClickClip;

    [Header("Setup")]
    public AudioSource sfxSource; 

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void PlayClip(AudioClip clip)
    {
        if (clip == null || sfxSource == null) return;
        sfxSource.PlayOneShot(clip);
    }

    public void PlayShoot() => PlayClip(shootClip);
    public void PlayHit() => PlayClip(hitClip);
    public void PlayFootstep() => PlayClip(footstepClip);
    public void PlayEnemyDeath() => PlayClip(enemyDeathClip);
    public void PlayTrapTrigger() => PlayClip(trapTriggerClip);
    public void PlayUIClick() => PlayClip(uiClickClip);
}