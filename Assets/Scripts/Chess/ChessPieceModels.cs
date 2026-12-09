using UnityEngine;

// Simple 3D chess pieces made of Unity's basic shapes: cylinders, spheres, cubes and capsules.
// Every piece stands on the same round foot, the top part shows which piece it is.
// A piece stands on the board at its origin and looks forward (+z).
// The sizes are for a square of size 1.
public static class ChessPieceModels
{
    // How tall every piece is (for the click collider and for the label above the piece)
    public static float Height(ChessPieceType type)
    {
        switch (type)
        {
            case ChessPieceType.Pawn: return 0.75f;
            case ChessPieceType.Knight: return 0.95f;
            case ChessPieceType.Bishop: return 1.07f;
            case ChessPieceType.Rook: return 0.9f;
            case ChessPieceType.Queen: return 1.17f;
            default: return 1.32f; // the king
        }
    }

    // Builds one piece inside the parent and returns its root object
    public static GameObject Build(ChessPieceType type, Material material, Transform parent)
    {
        GameObject root = new GameObject("Model");
        root.transform.SetParent(parent, false);

        // The round foot, the same for all pieces
        Cylinder(root, material, 0f, 0.08f, 0.62f);
        Cylinder(root, material, 0.08f, 0.06f, 0.5f);

        switch (type)
        {
            case ChessPieceType.Pawn: Pawn(root, material); break;
            case ChessPieceType.Knight: Knight(root, material); break;
            case ChessPieceType.Bishop: Bishop(root, material); break;
            case ChessPieceType.Rook: Rook(root, material); break;
            case ChessPieceType.Queen: Queen(root, material); break;
            default: King(root, material); break;
        }

        // One collider around the whole piece, so the mouse can click it
        CapsuleCollider click = root.AddComponent<CapsuleCollider>();
        float height = Height(type);
        click.radius = 0.3f;
        click.height = height;
        click.center = new Vector3(0f, height / 2f, 0f);

        return root;
    }

    // ------------------------------------------------------------------ the pieces

    static void Pawn(GameObject root, Material material)
    {
        Cylinder(root, material, 0.14f, 0.3f, 0.26f);  // body
        Cylinder(root, material, 0.44f, 0.04f, 0.36f); // collar
        Ball(root, material, 0.6f, 0.3f);              // head
    }

    static void Knight(GameObject root, Material material)
    {
        Cylinder(root, material, 0.14f, 0.18f, 0.36f); // body
        // The neck leans back, the head looks forward and a little down
        Box(root, material, new Vector3(0f, 0.5f, -0.03f), new Vector3(0.22f, 0.42f, 0.3f), -12f);
        Box(root, material, new Vector3(0f, 0.74f, 0.08f), new Vector3(0.22f, 0.2f, 0.42f), 25f);
        // The mane on the back of the neck and two ears
        Box(root, material, new Vector3(0f, 0.6f, -0.17f), new Vector3(0.08f, 0.44f, 0.08f), -12f);
        Box(root, material, new Vector3(0.06f, 0.88f, -0.04f), new Vector3(0.05f, 0.1f, 0.05f), 0f);
        Box(root, material, new Vector3(-0.06f, 0.88f, -0.04f), new Vector3(0.05f, 0.1f, 0.05f), 0f);
    }

    static void Bishop(GameObject root, Material material)
    {
        Capsule(root, material, 0.12f, 0.66f, 0.32f);  // body
        Cylinder(root, material, 0.6f, 0.04f, 0.38f);  // collar
        Ball(root, material, new Vector3(0f, 0.84f, 0f), new Vector3(0.26f, 0.34f, 0.26f)); // pointed head
        Ball(root, material, new Vector3(0f, 1.03f, 0f), Vector3.one * 0.08f);              // small ball on top
    }

    static void Rook(GameObject root, Material material)
    {
        Cylinder(root, material, 0.14f, 0.56f, 0.4f);  // tower
        Cylinder(root, material, 0.7f, 0.08f, 0.5f);   // wider top
        // Four battlements around the top
        for (int i = 0; i < 4; i++)
        {
            float angle = 45f + i * 90f;
            float radians = angle * Mathf.Deg2Rad;
            Vector3 position = new Vector3(Mathf.Sin(radians) * 0.16f, 0.84f, Mathf.Cos(radians) * 0.16f);
            Part(root, PrimitiveType.Cube, material, position, new Vector3(0.13f, 0.12f, 0.13f),
                Quaternion.Euler(0f, angle, 0f));
        }
    }

    static void Queen(GameObject root, Material material)
    {
        Cylinder(root, material, 0.14f, 0.32f, 0.4f);  // lower body
        Cylinder(root, material, 0.46f, 0.32f, 0.3f);  // upper body
        Cylinder(root, material, 0.78f, 0.05f, 0.42f); // collar
        Ball(root, material, 0.95f, 0.3f);             // head
        // The crown: six small balls around the head and one on top
        for (int i = 0; i < 6; i++)
        {
            float radians = i * 60f * Mathf.Deg2Rad;
            Vector3 position = new Vector3(Mathf.Sin(radians) * 0.14f, 1.06f, Mathf.Cos(radians) * 0.14f);
            Ball(root, material, position, Vector3.one * 0.08f);
        }
        Ball(root, material, new Vector3(0f, 1.12f, 0f), Vector3.one * 0.1f);
    }

    static void King(GameObject root, Material material)
    {
        Cylinder(root, material, 0.14f, 0.36f, 0.42f); // lower body
        Cylinder(root, material, 0.5f, 0.32f, 0.32f);  // upper body
        Cylinder(root, material, 0.82f, 0.05f, 0.44f); // collar
        Cylinder(root, material, 0.87f, 0.16f, 0.34f); // crown
        Ball(root, material, new Vector3(0f, 1.04f, 0f), new Vector3(0.3f, 0.12f, 0.3f)); // top of the crown
        // The cross. Its arms go forward and back, so the camera sees the cross
        // when the piece looks to the side (like all pieces do while they stand still).
        Box(root, material, new Vector3(0f, 1.2f, 0f), new Vector3(0.07f, 0.24f, 0.07f), 0f);
        Box(root, material, new Vector3(0f, 1.22f, 0f), new Vector3(0.07f, 0.07f, 0.2f), 0f);
    }

    // ------------------------------------------------------------------ basic shapes

    // A cylinder that stands on "bottom" (Unity's cylinder is 2 high and 1 wide)
    static void Cylinder(GameObject root, Material material, float bottom, float height, float width)
    {
        Part(root, PrimitiveType.Cylinder, material, new Vector3(0f, bottom + height / 2f, 0f),
            new Vector3(width, height / 2f, width), Quaternion.identity);
    }

    // A capsule that stands on "bottom" (Unity's capsule is also 2 high and 1 wide)
    static void Capsule(GameObject root, Material material, float bottom, float height, float width)
    {
        Part(root, PrimitiveType.Capsule, material, new Vector3(0f, bottom + height / 2f, 0f),
            new Vector3(width, height / 2f, width), Quaternion.identity);
    }

    // A ball in the middle of the piece, "y" is the height of its center
    static void Ball(GameObject root, Material material, float y, float size)
    {
        Ball(root, material, new Vector3(0f, y, 0f), Vector3.one * size);
    }

    static void Ball(GameObject root, Material material, Vector3 position, Vector3 size)
    {
        Part(root, PrimitiveType.Sphere, material, position, size, Quaternion.identity);
    }

    // A box, "tilt" turns it forward (+) or back (-) in degrees
    static void Box(GameObject root, Material material, Vector3 position, Vector3 size, float tilt)
    {
        Part(root, PrimitiveType.Cube, material, position, size, Quaternion.Euler(tilt, 0f, 0f));
    }

    // One basic shape of the piece. Its own collider is removed (the whole piece has one).
    static void Part(GameObject root, PrimitiveType shape, Material material, Vector3 position, Vector3 scale, Quaternion rotation)
    {
        GameObject part = GameObject.CreatePrimitive(shape);
        part.name = shape.ToString();
        Object.Destroy(part.GetComponent<Collider>());

        part.transform.SetParent(root.transform, false);
        part.transform.localPosition = position;
        part.transform.localRotation = rotation;
        part.transform.localScale = scale;
        part.GetComponent<Renderer>().sharedMaterial = material;
    }
}
