using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    public void Play()
    {
        PlayerController.mode = 1;   // solo
        SceneManager.LoadScene("GameScene");
    }
}