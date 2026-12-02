using System.Collections;
using UnityEngine;

public class HitFlash : MonoBehaviour
{
    [SerializeField] SpriteRenderer sr;
    [SerializeField] float flashTime = 0.08f;
    static readonly int FlashId = Shader.PropertyToID("_FlashAmount");
    MaterialPropertyBlock block;

    void Awake()
    {
        if (sr == null) sr = GetComponent<SpriteRenderer>();
        block = new MaterialPropertyBlock();
    }

    public void Flash()
    {
        if (!JuiceSwitch.On) return;
        StopAllCoroutines();
        StartCoroutine(FlashRoutine());
    }

    IEnumerator FlashRoutine()
    {
        Set(1f);
        yield return new WaitForSeconds(flashTime);
        for (float a = 1f; a > 0f; a -= Time.deltaTime * 20f) { Set(a); yield return null; }
        Set(0f);
    }

    void Set(float v) { sr.GetPropertyBlock(block); block.SetFloat(FlashId, v); sr.SetPropertyBlock(block); }
}