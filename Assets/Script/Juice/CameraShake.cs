using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    Transform cam;
    Vector3 home;

    void Start() { cam = Camera.main.transform; home = cam.localPosition; }

    public void Shake(float time = 0.2f, float strength = 0.15f)
    {
        StopAllCoroutines();
        if (cam != null) cam.localPosition = home;
        StartCoroutine(ShakeRoutine(time, strength));
    }

    IEnumerator ShakeRoutine(float time, float strength)
    {
        for (float t = 0f; t < time; t += Time.deltaTime)
        {
            float k = 1f - t / time;
            cam.localPosition = home + (Vector3)Random.insideUnitCircle * strength * k * k;
            yield return null;
        }
        cam.localPosition = home;
    }

    void OnDisable() { if (cam != null) cam.localPosition = home; }
}