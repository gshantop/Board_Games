using UnityEngine;

// Turns an object all the time (the swirl on the portal tiles)
public class SpinScript : MonoBehaviour
{
    // Degrees per second around the object's own Z axis
    public float speed = 120f;

    void Update()
    {
        transform.Rotate(0f, 0f, speed * Time.deltaTime, Space.Self);
    }
}
