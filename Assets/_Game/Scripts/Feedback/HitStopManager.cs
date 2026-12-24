using System.Collections;
using UnityEngine;

/// <summary>Freezes the game for a few hundredths of a second on heavy hits.</summary>
public class HitStopManager : MonoBehaviour
{
    public static HitStopManager Instance { get; private set; }

    private Coroutine routine;

    private void Awake() => Instance = this;
    private void OnDisable() => GameClock.SetHitStop(false);

    public void Play(float seconds)
    {
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(Run(seconds));
    }

    private IEnumerator Run(float seconds)
    {
        GameClock.SetHitStop(true);
        yield return new WaitForSecondsRealtime(seconds);
        GameClock.SetHitStop(false);
        routine = null;
    }
}
