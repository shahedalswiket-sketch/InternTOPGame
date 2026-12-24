using System;
using UnityEngine;

/// <summary>Tells the game when the player walks (or is standing) in the open doorway.</summary>
[RequireComponent(typeof(BoxCollider))]
public class ExitTrigger : MonoBehaviour
{
    public event Action OnPlayerEntered;

    private void OnTriggerStay(Collider other)
    {
        if (other.TryGetComponent(out Player _)) OnPlayerEntered?.Invoke();
    }
}
