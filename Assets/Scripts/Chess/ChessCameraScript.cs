using System.Collections;
using UnityEngine;

// The camera is a child of this object, and this object stands in the middle of the board.
// In a game of two players on one computer this object turns half a circle after every move,
// so the board turns to the player whose turn it is: White sees the board from the white side,
// Black from the black side. Against the computer the camera always stays at the white side.
// Only this object turns, the camera keeps its own place inside it,
// so the camera shake and the fitting to the screen work just like before.
public class ChessCameraScript : MonoBehaviour
{
    // How long one turn around the board takes (seconds at the normal move speed)
    public float turnDuration = 1.2f;

    // 0 = the camera is at the white side, 180 = at the black side
    float angle;
    Quaternion startRotation;

    // The side of the board that the camera looks from
    public ChessSide Side { get; private set; }

    void Awake()
    {
        startRotation = transform.rotation;
        Side = ChessSide.White;
    }

    // Goes around the board to the side of the player. Nothing happens if the camera is already there.
    // speed: Settings > Move speed (1 = normal, 2 = two times faster)
    public IEnumerator TurnTo(ChessSide side, float speed)
    {
        if (side == Side)
            yield break;

        Side = side;
        float from = angle;
        // Always the same way round, like walking around the table
        float to = angle + 180f;
        float duration = turnDuration / Mathf.Max(0.1f, speed);

        // Time.deltaTime is 0 during the pause, so the camera waits too
        float time = 0f;
        while (time < duration)
        {
            time += Time.deltaTime;
            // Slow at the start and at the end, fast in the middle
            float t = Mathf.SmoothStep(0f, 1f, time / duration);
            SetAngle(Mathf.Lerp(from, to, t));
            yield return null;
        }

        // Exactly 0 or 180 at the end (360 is the same as 0)
        SetAngle(Mathf.Repeat(to, 360f));
    }

    void SetAngle(float newAngle)
    {
        angle = newAngle;
        transform.rotation = Quaternion.Euler(0f, angle, 0f) * startRotation;
    }
}
