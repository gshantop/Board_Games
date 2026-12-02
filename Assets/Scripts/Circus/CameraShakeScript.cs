using UnityEngine;

// Shakes the camera for a moment (hot lava, bone trap, a portal that takes the player back)
public class CameraShakeScript : MonoBehaviour
{
    Vector3 basePosition;
    float duration;
    float timer;
    float strength;

    void Awake()
    {
        basePosition = transform.localPosition;
    }

    public void Shake(float time, float amount)
    {
        duration = Mathf.Max(0.01f, time);
        timer = duration;
        strength = amount;
    }

    void LateUpdate()
    {
        if (timer <= 0f)
            return;

        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            transform.localPosition = basePosition;
            return;
        }

        // The shake gets weaker until it stops
        transform.localPosition = basePosition + Random.insideUnitSphere * strength * (timer / duration);
    }
}
