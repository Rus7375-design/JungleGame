using UnityEngine;
using TMPro;

public class FpsCounter : MonoBehaviour
{
    [SerializeField] TMP_Text label;
    float timer;
    int frames;

    void Awake() { Application.targetFrameRate = 60; }

    void Update()
    {
        frames++;
        timer += Time.unscaledDeltaTime;
        if (timer < 0.5f) return;
        label.text = Mathf.RoundToInt(frames / timer) + " FPS";
        frames = 0; timer = 0f;
    }
}