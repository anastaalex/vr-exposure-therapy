using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FallWhooshController : MonoBehaviour
{
    public Transform player;
    public AudioSource windSource;

    public float minHeight = 30f;
    public float maxHeight = 120f;

    public float minVolume = 0.2f;
    public float maxVolume = 1.0f;

    void Update()
    {
        if (player == null || windSource == null)
            return;

        float height = player.position.y;

        float t = Mathf.InverseLerp(minHeight, maxHeight, height);
        windSource.volume = Mathf.Lerp(minVolume, maxVolume, t);
    }
}