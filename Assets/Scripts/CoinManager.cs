using System.Collections.Generic;
using UnityEngine;

public class CoinManager : MonoBehaviour
{
    public Sprite coinSprite;
    public AudioClip coinSound;     // drag your coin here
    public float coinSize = 0.35f;

    public int coinCount;

    readonly List<Transform> coins = new List<Transform>();
    float spacing, nextZ;
    PlayerController player;

    void Start()
    {
        // Place coins halfway between barriers
        player = FindAnyObjectByType<PlayerController>();
        spacing = FindAnyObjectByType<ObstacleSpawner>().spacing;
        nextZ = 30f + spacing / 2f;
    }

    void Update()
    {
        if (!player.enabled) return;   // game over

        Vector3 p = player.transform.position;
        Vector3 q = player.twin.position;

        while (nextZ < p.z + 100f)
        {
            GameObject c = new GameObject("Coin");
            c.AddComponent<SpriteRenderer>().sprite = coinSprite;
            float y = Random.value < 0.5f ? 0.5f : 5.5f;
            c.transform.position = new Vector3(Random.Range(-1, 2) * 2f, y, nextZ);
            c.transform.localScale = Vector3.one * coinSize;
            coins.Add(c.transform);
            nextZ += spacing;
        }

        for (int i = coins.Count - 1; i >= 0; i--)
        {
            coins[i].Rotate(0, 180f * Time.deltaTime, 0);

            bool collected = (coins[i].position - p).magnitude < 1f ||
                             (coins[i].position - q).magnitude < 1f;
            if (collected)
{
    coinCount++;
    if (coinSound != null)
        AudioSource.PlayClipAtPoint(coinSound, Camera.main.transform.position);
}

            if (collected || coins[i].position.z < p.z - 10f)
            {
                Destroy(coins[i].gameObject);
                coins.RemoveAt(i);
            }
        }
    }
}