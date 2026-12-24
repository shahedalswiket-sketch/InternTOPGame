using UnityEngine;

// drag another clip on a field to change a sound
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Player")]
    public AudioClip shoot;
    public AudioClip playerHit;
    public AudioClip footstep;

    [Header("Enemies")]
    public AudioClip enemyHit;
    public AudioClip enemyDeath;
    public AudioClip bossSlam;

    [Header("World")]
    public AudioClip trap;
    public AudioClip levelClear;
    public AudioClip upgrade;
    public AudioClip win;
    public AudioClip lose;

    [Header("UI")]
    public AudioClip uiClick;

    [Header("Sources")]
    public AudioSource sfxSource;
    public AudioSource musicSource;

    private void Awake() => Instance = this;

    public void PlayShoot() => Play(shoot, 0.35f, 0.08f);
    public void PlayPlayerHit() => Play(playerHit, 0.8f);
    public void PlayFootstep() => Play(footstep, 0.15f, 0.1f);
    public void PlayEnemyHit() => Play(enemyHit, 0.3f, 0.1f);
    public void PlayEnemyDeath() => Play(enemyDeath, 0.5f, 0.1f);
    public void PlaySlam() => Play(bossSlam, 0.9f);
    public void PlayTrap() => Play(trap, 0.5f);
    public void PlayLevelClear() => Play(levelClear, 0.6f);
    public void PlayUpgrade() => Play(upgrade, 0.7f);
    public void PlayClick() => Play(uiClick, 0.7f);
    public void PlayWin() { StopMusic(); Play(win, 0.9f); }
    public void PlayLose() { StopMusic(); Play(lose, 0.9f); }

    public void PlayClip(AudioClip clip, float volume) => Play(clip, volume, 0.1f);

    private void StopMusic()
    {
        if (musicSource != null) musicSource.Stop();
    }

    private void Play(AudioClip clip, float volume, float pitchRange = 0f)
    {
        if (clip == null || sfxSource == null) return;
        sfxSource.pitch = 1f + Random.Range(-pitchRange, pitchRange);
        sfxSource.PlayOneShot(clip, volume);
    }
}
