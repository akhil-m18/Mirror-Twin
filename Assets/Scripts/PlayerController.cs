using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float forwardSpeed = 10f;
    public float sideSpeed = 8f;
    public float flipSpeed = 20f;
    public AudioClip swapSound;
    public float acceleration = 0.2f;   // speed gained each second

    const float FloorY = 0.5f;
    const float CeilingY = 5.5f;
    const float HalfWidth = 3f;

    // 1 = solo, 2 = with a friend (set by the menu)
    public static int mode = 1;

    [HideInInspector] public Transform twin;
    bool swapped;
    Transform floor, ceiling;
    Transform[] stripes = new Transform[40];

    void Start()
    {
        transform.position = new Vector3(0, FloorY, 0);

        floor = Box("Floor", new Vector3(0, -0.25f, 0), new Vector3(7, 0.5f, 200), new Color(0.1f, 0.1f, 0.25f));
        ceiling = Box("Ceiling", new Vector3(0, 6.25f, 0), new Vector3(7, 0.5f, 200), new Color(0.1f, 0.1f, 0.25f));

        // Player 2's cube
        twin = Box("Twin", new Vector3(0, CeilingY, 0), Vector3.one, Color.cyan * 3f);

        // Stripes make the forward movement visible
        for (int i = 0; i < stripes.Length; i++)
        {
            float y = i % 2 == 0 ? 0.01f : 5.99f;
            stripes[i] = Box("Stripe", new Vector3(0, y, (i / 2) * 5f), new Vector3(7, 0.02f, 0.2f), Color.cyan * 2f);
        }

        GetComponent<Renderer>().material.color = Color.yellow * 3f;
    }

    void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null || mode == 0) return;

        forwardSpeed += acceleration * Time.deltaTime;

        // Player 1 uses A / D, Player 2 uses the arrow keys
        float side1 = 0, side2 = 0;
        if (kb.aKey.isPressed) side1 -= 1;
        if (kb.dKey.isPressed) side1 += 1;
        if (kb.leftArrowKey.isPressed) side2 -= 1;
        if (kb.rightArrowKey.isPressed) side2 += 1;

        // Solo: either set of keys steers, and the twin mirrors you
        bool solo = mode == 1;
        if (solo) side1 = Mathf.Clamp(side1 + side2, -1, 1);

        if (kb.wKey.wasPressedThisFrame || kb.upArrowKey.wasPressedThisFrame ||
            (solo && kb.spaceKey.wasPressedThisFrame)) {
    swapped = !swapped;
    if (swapSound != null)
        AudioSource.PlayClipAtPoint(swapSound, Camera.main.transform.position);
}

        Vector3 p = transform.position;
        p.z += forwardSpeed * Time.deltaTime;
        p.x = Mathf.Clamp(p.x + side1 * sideSpeed * Time.deltaTime, -HalfWidth, HalfWidth);
        p.y = Mathf.MoveTowards(p.y, swapped ? CeilingY : FloorY, flipSpeed * Time.deltaTime);
        transform.position = p;

        Vector3 q = twin.position;
        q.z = p.z;
        q.x = solo ? -p.x : Mathf.Clamp(q.x + side2 * sideSpeed * Time.deltaTime, -HalfWidth, HalfWidth);
        q.y = Mathf.MoveTowards(q.y, swapped ? FloorY : CeilingY, flipSpeed * Time.deltaTime);
        twin.position = q;
    }

    void LateUpdate()
    {
        float z = transform.position.z;

        Camera.main.transform.position = new Vector3(0, 3, z - 8);
        Camera.main.transform.rotation = Quaternion.identity;

        floor.position = new Vector3(0, -0.25f, z + 80);
        ceiling.position = new Vector3(0, 6.25f, z + 80);

        foreach (Transform s in stripes)
        {
            if (s.position.z < z - 10) s.position += Vector3.forward * 100f;
        }
    }

        Transform Box(string boxName, Vector3 pos, Vector3 size, Color color)
    {
        GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        box.name = boxName;
        box.transform.position = pos;
        box.transform.localScale = size;
        box.GetComponent<Renderer>().material = GetComponent<Renderer>().sharedMaterial;
        box.GetComponent<Renderer>().material.color = color;
        return box.transform;
    }
}