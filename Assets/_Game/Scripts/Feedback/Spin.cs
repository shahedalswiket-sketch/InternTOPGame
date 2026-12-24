using UnityEngine;

// degrees per second on each axis
public class Spin : MonoBehaviour
{
    public Vector3 speed = new Vector3(0f, 90f, 0f);

    private void Update() => transform.Rotate(speed * Time.deltaTime, Space.Self);
}
