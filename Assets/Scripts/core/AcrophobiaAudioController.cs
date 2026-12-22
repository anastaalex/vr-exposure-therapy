using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AcrophobiaAudioController : MonoBehaviour
{
    public AudioSource citySource;
    public AudioSource windSource;

    [Range(1, 3)]
    public int currentStage = 1;

    public void SetStage1()
    {
        currentStage = 1;
        ApplyStageAudio();
    }

    public void SetStage2()
    {
        currentStage = 2;
        ApplyStageAudio();
    }

    public void SetStage3()
    {
        currentStage = 3;
        ApplyStageAudio();
    }

    void Start()
    {
        ApplyStageAudio();
    }

    private void ApplyStageAudio()
    {
        if (citySource != null)
        {
            switch (currentStage)
            {
                case 1:
                    citySource.volume = 0.35f;
                    break;
                case 2:
                    citySource.volume = 0.18f;
                    break;
                case 3:
                    citySource.volume = 0.05f;
                    break;
            }
        }

        if (windSource != null)
        {
            switch (currentStage)
            {
                case 1:
                    windSource.volume = 0.12f;
                    break;
                case 2:
                    windSource.volume = 0.35f;
                    break;
                case 3:
                    windSource.volume = 0.80f;
                    break;
            }
        }
    }
}