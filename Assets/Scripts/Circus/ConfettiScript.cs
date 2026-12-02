using System.Collections;
using UnityEngine;

// Small colorful pieces that fly up and fall down - used for lucky tiles and for the winner
public class ConfettiScript : MonoBehaviour
{
    public Sprite[] pieceSprites;
    public Material pieceMaterial;
    public Color[] colors =
    {
        new Color(1f, 0.85f, 0.2f),
        new Color(1f, 0.4f, 0.6f),
        new Color(0.4f, 0.85f, 1f),
        new Color(0.55f, 1f, 0.4f),
        Color.white
    };
    public int count = 24;
    public float speed = 3.5f;
    public float gravity = 9f;
    public float lifetime = 1.4f;
    public float pieceSize = 0.16f;

    public void Burst(Vector3 position)
    {
        Burst(position, count);
    }

    public void Burst(Vector3 position, int amount)
    {
        if (pieceSprites == null || pieceSprites.Length == 0)
            return;

        StartCoroutine(BurstRoutine(position, amount));
    }

    IEnumerator BurstRoutine(Vector3 position, int amount)
    {
        Camera cam = Camera.main;
        Transform[] pieces = new Transform[amount];
        SpriteRenderer[] renderers = new SpriteRenderer[amount];
        Vector3[] velocities = new Vector3[amount];
        float[] spins = new float[amount];

        for (int i = 0; i < amount; i++)
        {
            GameObject piece = new GameObject("Confetti");
            piece.transform.position = position;
            piece.transform.localScale = Vector3.one * pieceSize * Random.Range(0.7f, 1.3f);

            SpriteRenderer sr = piece.AddComponent<SpriteRenderer>();
            sr.sprite = pieceSprites[Random.Range(0, pieceSprites.Length)];
            sr.color = colors[Random.Range(0, colors.Length)];
            sr.sortingOrder = 10;
            if (pieceMaterial != null)
                sr.sharedMaterial = pieceMaterial;

            // Up and a bit to every side
            Vector2 side = Random.insideUnitCircle * speed * 0.5f;
            velocities[i] = new Vector3(side.x, Random.Range(speed * 0.8f, speed * 1.3f), side.y);
            spins[i] = Random.Range(-540f, 540f);
            pieces[i] = piece.transform;
            renderers[i] = sr;
        }

        float time = 0f;
        while (time < lifetime)
        {
            time += Time.deltaTime;
            // The pieces fade away during the last part of their life
            float alpha = 1f - Mathf.Clamp01((time - lifetime * 0.6f) / (lifetime * 0.4f));

            for (int i = 0; i < amount; i++)
            {
                velocities[i] += Vector3.down * gravity * Time.deltaTime;
                pieces[i].position += velocities[i] * Time.deltaTime;

                Quaternion facing = cam != null ? cam.transform.rotation : Quaternion.identity;
                pieces[i].rotation = facing * Quaternion.Euler(0f, 0f, spins[i] * time);

                Color c = renderers[i].color;
                c.a = alpha;
                renderers[i].color = c;
            }

            yield return null;
        }

        for (int i = 0; i < amount; i++)
            Destroy(pieces[i].gameObject);
    }
}
