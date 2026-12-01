using UnityEngine;

// Moves the texture slowly, so the water around the board looks alive
public class TextureScrollScript : MonoBehaviour
{
    public Vector2 speed = new Vector2(0.03f, 0.015f);
    public string textureName = "_BaseMap";

    Material material;
    Vector2 offset;

    void Start()
    {
        material = GetComponent<Renderer>().material;
        if (material.HasProperty(textureName))
            offset = material.GetTextureOffset(textureName);
        else
            enabled = false;
    }

    void Update()
    {
        offset += speed * Time.deltaTime;
        offset.x %= 1f;
        offset.y %= 1f;
        material.SetTextureOffset(textureName, offset);
    }
}
