using UnityEngine;

// What happens when a player stops on the tile
public enum TileType
{
    Normal,
    Start,
    Finish,
    Forward,    // good: the player runs forward
    ExtraTurn,  // good: the player throws the dice once more
    Back,       // bad: the player has to go back
    SkipTurn    // bad: the player misses the next turn
}

public class TileScript : MonoBehaviour
{
    public TileType type = TileType.Normal;
    // How many tiles a Forward / Back tile moves the player
    public int steps = 0;
    // Place of the tile on the path, BoardScript fills it in
    public int index;

    Vector3 basePosition;
    float bounceTimer = -1f;
    const float BounceTime = 0.25f;

    void Awake()
    {
        basePosition = transform.localPosition;
    }

    public bool IsGood
    {
        get { return type == TileType.Forward || type == TileType.ExtraTurn; }
    }

    public bool IsBad
    {
        get { return type == TileType.Back || type == TileType.SkipTurn; }
    }

    // The middle of the top side, where the players stand
    public Vector3 TopCenter
    {
        get
        {
            Vector3 center = transform.parent != null ? transform.parent.TransformPoint(basePosition) : basePosition;
            return center + Vector3.up * (transform.lossyScale.y * 0.5f);
        }
    }

    // The tile sinks a little bit when somebody steps on it
    public void Bounce()
    {
        bounceTimer = 0f;
    }

    void Update()
    {
        if (bounceTimer < 0f)
            return;

        bounceTimer += Time.deltaTime;
        float t = bounceTimer / BounceTime;

        if (t >= 1f)
        {
            transform.localPosition = basePosition;
            bounceTimer = -1f;
            return;
        }

        transform.localPosition = basePosition + Vector3.down * Mathf.Sin(t * Mathf.PI) * 0.06f;
    }
}
