using System.Collections;
using UnityEngine;

public class CrashFeedback : MonoBehaviour
{
    public AudioClip crashSound;       // drag crash.wav here
    public float shakeTime = 0.4f;
    public float shakeStrength = 0.4f;

    public void Play()
    {
        if (crashSound != null)
            AudioSource.PlayClipAtPoint(crashSound, transform.position);

        StartCoroutine(Shake());
    }

    IEnumerator Shake()
    {
        Vector3 start = transform.position;

        for (float t = 0; t < shakeTime; t += Time.deltaTime)
        {
            float fade = 1f - t / shakeTime;   // shake gets weaker
            transform.position = start + Random.insideUnitSphere * shakeStrength * fade;
            yield return null;
        }

        transform.position = start;
    }
}