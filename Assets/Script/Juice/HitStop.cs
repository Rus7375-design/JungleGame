using System.Collections;
using UnityEngine;

public class HitStop : MonoBehaviour
{
    bool frozen;

    public void Freeze(float seconds = 0.05f)
    {
        if (frozen || Time.timeScale == 0f) return;
        StartCoroutine(FreezeRoutine(seconds));
    }

    IEnumerator FreezeRoutine(float seconds)
    {
        frozen = true;
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(seconds);
        if (!PauseMenu.Paused) Time.timeScale = 1f;  
        frozen = false;
    }

    void OnDisable() { 
        if (frozen) { Time.timeScale = 1f; frozen = false; } 
        }
}