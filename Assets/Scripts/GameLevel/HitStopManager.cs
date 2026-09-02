using System.Collections;
using UnityEngine;

public class HitStopManager : MonoBehaviour
{
    public static HitStopManager Instance { get; private set; }

    private Coroutine activeHitStop;

    private void Awake()
    {
        Instance = this;
    }

    public void DoHitStop(float duration)
    {
        if (activeHitStop != null)
            StopCoroutine(activeHitStop);

        activeHitStop = StartCoroutine(HitStopRoutine(duration));
    }

    private IEnumerator HitStopRoutine(float duration)
    {
        float previousScale = Time.timeScale;
        Time.timeScale = 0f;

        yield return new WaitForSecondsRealtime(duration);

        Time.timeScale = previousScale > 0f ? previousScale : 1f;
        activeHitStop = null;
    }
}