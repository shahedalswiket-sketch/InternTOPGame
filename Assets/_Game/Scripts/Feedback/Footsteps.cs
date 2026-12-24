using UnityEngine;

/// <summary>Plays a footstep sound every time the player has walked a set distance.</summary>
public class Footsteps : MonoBehaviour
{
    public float stepDistance = 2f;

    private Vector3 lastPosition;
    private float walked;

    private void OnEnable() => lastPosition = transform.position;

    private void Update()
    {
        float moved = Vector3.Distance(transform.position, lastPosition);
        lastPosition = transform.position;
        if (moved > 2f) return; // teleported to the next level

        walked += moved;
        if (walked < stepDistance) return;
        walked = 0f;
        if (AudioManager.Instance != null) AudioManager.Instance.PlayFootstep();
    }
}
