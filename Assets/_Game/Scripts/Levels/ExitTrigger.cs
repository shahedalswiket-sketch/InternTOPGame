using System;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class ExitTrigger : MonoBehaviour
{
    public event Action OnPlayerEntered;

    private void OnTriggerStay(Collider other)
    {
        if (other.TryGetComponent(out Player _)) OnPlayerEntered?.Invoke();
    }
}
