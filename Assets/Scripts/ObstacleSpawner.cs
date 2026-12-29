using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ObstacleSpawner : MonoBehaviour
{
    public float spacing = 12f;

    readonly List<Transform> barriers = new List<Transform>();
    float nextZ = 30f;
    bool gameOver;

    void Update()
    {
        if (gameOver)
        {
            if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }

        Vector3 p = transform.position;
        Vector3 q = GetComponent<PlayerController>().twin.position;

        // Spawn barriers ahead of the player
        while (nextZ < p.z + 100f)
        {
            float x = Random.Range(-1, 2) * 2f;
            float y = Random.value < 0.5f ? 0.75f : 5.25f;

            GameObject b = GameObject.CreatePrimitive(PrimitiveType.Cube);
            b.transform.position = new Vector3(x, y, nextZ);
            b.transform.localScale = new Vector3(2.5f, 1.5f, 0.5f);
            b.GetComponent<Renderer>().material = GetComponent<Renderer>().sharedMaterial;
            b.GetComponent<Renderer>().material.color = Color.magenta * 2f;
            barriers.Add(b.transform);

            nextZ += spacing;
        }

        for (int i = barriers.Count - 1; i >= 0; i--)
        {
            Vector3 d = barriers[i].position - p;

            if (Hits(d) || Hits(barriers[i].position - q))
            {
                gameOver = true;
                GameObject.Find("GameMusic").GetComponent<AudioSource>().Stop();
                FindAnyObjectByType<CrashFeedback>().Play();
                GetComponent<PlayerController>().enabled = false;
            }
            else if (d.z < -10f)
            {
                Destroy(barriers[i].gameObject);
                barriers.RemoveAt(i);
            }
        }
    }

    bool Hits(Vector3 d)
    {
        return Mathf.Abs(d.x) < 1.75f && Mathf.Abs(d.y) < 1.25f && Mathf.Abs(d.z) < 0.75f;
    }

}