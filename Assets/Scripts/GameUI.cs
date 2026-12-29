using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameUI : MonoBehaviour
{
    public Font pixelFont;      // drag PressStart2P here

    PlayerController player;
    CoinManager coins;
    int score, best;

    void Start()
    {
        player = FindAnyObjectByType<PlayerController>();
        coins = FindAnyObjectByType<CoinManager>();
        best = PlayerPrefs.GetInt("Best", 0);
    }

    void Update()
    {
        if (player.enabled)
        {
            score = (int)player.transform.position.z + coins.coinCount * 10;
            return;
        }

        // Game over: save a new best score
        if (score > best)
        {
            best = score;
            PlayerPrefs.SetInt("Best", best);
            PlayerPrefs.Save();
        }

        if (Keyboard.current != null && Keyboard.current.mKey.wasPressedThisFrame)
            SceneManager.LoadScene("MenuScene");
    }

    void OnGUI()
    {
        if (player == null) return;

        float h = Screen.height, w = Screen.width;

        Write(new Rect(30, 25, w, h * 0.06f), "SCORE " + score, 0.035f, Color.cyan, TextAnchor.UpperLeft);
        Write(new Rect(0, 25, w - 30, h * 0.06f), "BEST " + best, 0.035f, Color.yellow, TextAnchor.UpperRight);

        if (player.enabled)
        {
            if (player.transform.position.z < 40f)
                Write(new Rect(0, h * 0.82f, w, h * 0.06f), "A/D: MOVE   SPACE: SWAP", 0.025f, Color.white, TextAnchor.MiddleCenter);
        }
        else
        {
            GUI.Box(new Rect(w * 0.2f, h * 0.3f, w * 0.6f, h * 0.4f), "");
            Write(new Rect(0, h * 0.35f, w, h * 0.1f), "GAME OVER", 0.07f, Color.magenta, TextAnchor.MiddleCenter);
            Write(new Rect(0, h * 0.48f, w, h * 0.07f), "SCORE " + score, 0.04f, Color.white, TextAnchor.MiddleCenter);
            Write(new Rect(0, h * 0.60f, w, h * 0.06f), "R: RETRY   M: MENU", 0.025f, Color.cyan, TextAnchor.MiddleCenter);
        }
    }

    void Write(Rect area, string text, float size, Color color, TextAnchor anchor)
    {
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.font = pixelFont;
        style.fontSize = (int)(Screen.height * size);
        style.alignment = anchor;
        style.normal.textColor = color;
        style.hover.textColor = color;
        GUI.Label(area, text, style);
    }
}