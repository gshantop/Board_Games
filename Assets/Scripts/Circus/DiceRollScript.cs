using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class DiceRollScript : MonoBehaviour
{
    Rigidbody rb;
    Vector3 pos;
    [SerializeField] private float maxRandForce, startRollingForce;
    float forceX, forceY, forceZ;
    public string diceFaceNumb;
    public bool isLanded = false;
    public bool firstThrow = false;

    // The game manager allows the player to click the dice only during the player's turn
    public bool canRoll = true;
    // The dice gently turns while it waits for a click, so it is clear it can be thrown
    public float idleSpinSpeed = 40f;
    // If the dice is still moving after this many seconds, it is thrown again
    public float maxRollTime = 8f;

    // The game manager listens to this, the rolled number is passed along
    public event Action<int> OnLanded;

    public bool IsRolling { get; private set; }

    SoundEffectsScript soundEffects;
    Transform[] sides;
    float rollTimer;
    float stillTimer;

    void Awake()
    {
        Initialize();
    }

    private void Initialize()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        pos = transform.position;
        transform.rotation = UnityEngine.Random.rotation;
        soundEffects = FindFirstObjectByType<SoundEffectsScript>();

        // The children "1" ... "6" mark the sides. The one that touches the board
        // has the name of the number that is on the top side.
        sides = new Transform[6];
        for (int i = 0; i < 6; i++)
            sides[i] = transform.Find((i + 1).ToString());
    }

    void Update()
    {
        if (rb == null)
            return;

        if (!IsRolling && !isLanded)
        {
            // Waiting for a throw
            transform.Rotate(Vector3.up, idleSpinSpeed * Time.deltaTime, Space.World);

            if (canRoll && !PauseScript.IsPaused && Input.GetMouseButtonDown(0) && !IsPointerOverUI() && IsClicked())
                RollDice();
        }
    }

    // A click on a button must not throw the dice that is behind it
    bool IsPointerOverUI()
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }

    void FixedUpdate()
    {
        if (!IsRolling)
            return;

        rollTimer += Time.fixedDeltaTime;

        // Fell off the board or rolls for too long - throw again
        if (transform.position.y < pos.y - 10f || rollTimer > maxRollTime)
        {
            RollDice();
            return;
        }

        bool still = rb.IsSleeping() ||
            (rb.linearVelocity.sqrMagnitude < 0.0004f && rb.angularVelocity.sqrMagnitude < 0.0004f);

        if (rollTimer > 0.5f && still)
            stillTimer += Time.fixedDeltaTime;
        else
            stillTimer = 0f;

        if (stillTimer > 0.3f)
            Land();
    }

    bool IsClicked()
    {
        Camera cam = Camera.main;
        if (cam == null)
            return false;

        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        // The side markers are triggers around the dice, so a click on them counts too
        if (Physics.Raycast(ray, out hit, 200f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide))
            return hit.collider != null && hit.collider.attachedRigidbody == rb;

        return false;
    }

    public void RollDice()
    {
        if (rb == null)
            return;

        firstThrow = true;
        isLanded = false;
        diceFaceNumb = "";
        IsRolling = true;
        rollTimer = 0f;
        stillTimer = 0f;

        // Every throw starts from the same place above the board
        rb.isKinematic = true;
        transform.position = pos;
        transform.rotation = UnityEngine.Random.rotation;
        rb.isKinematic = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        forceX = UnityEngine.Random.Range(0, maxRandForce);
        forceY = UnityEngine.Random.Range(0, maxRandForce);
        forceZ = UnityEngine.Random.Range(0, maxRandForce);
        rb.AddForce(Vector3.up * UnityEngine.Random.Range(800, startRollingForce));
        rb.AddTorque(forceX, forceY, forceZ);

        if (soundEffects != null)
            soundEffects.OnDice();
    }

    void Land()
    {
        int number = ReadTopNumber();

        // The dice stays on its edge (leans on something) - it is thrown again
        if (number == 0)
        {
            RollDice();
            return;
        }

        IsRolling = false;
        isLanded = true;
        diceFaceNumb = number.ToString();

        if (OnLanded != null)
            OnLanded(number);
    }

    // The side marker that is the lowest one touches the board
    int ReadTopNumber()
    {
        int number = 0;
        float lowest = float.MaxValue;
        Vector3 center = transform.position;

        for (int i = 0; i < sides.Length; i++)
        {
            if (sides[i] == null)
                continue;

            if (sides[i].position.y < lowest)
            {
                lowest = sides[i].position.y;
                number = i + 1;
            }
        }

        if (number == 0)
            return 0;

        // When the dice lies flat, the lowest marker is straight below the center
        Vector3 down = (sides[number - 1].position - center).normalized;
        if (Vector3.Dot(down, Vector3.down) < 0.9f)
            return 0;

        return number;
    }

    // Puts the dice back above the board, ready for the next throw
    public void ResetDice()
    {
        rb.isKinematic = true;
        firstThrow = false;
        isLanded = false;
        IsRolling = false;
        diceFaceNumb = "";
        transform.position = pos;
    }

    void OnCollisionEnter(Collision collision)
    {
        // A knock when the dice hits the board or a tile
        if (IsRolling && soundEffects != null && collision.relativeVelocity.magnitude > 2f)
            soundEffects.DiceHit();
    }
}
