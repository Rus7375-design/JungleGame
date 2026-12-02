using UnityEngine;
using UnityEngine.Rendering;
using TMPro;

public class JuiceSwitch : MonoBehaviour
{
    public static bool On = true;
    [SerializeField] Volume postVolume;
    [SerializeField] TMP_Text label;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic() { On = true; }

    void Awake() { Apply(); }
    public void Toggle() { On = !On; Apply(); }

    void Apply()
    {
        if (postVolume != null) postVolume.enabled = On;
        if (label != null) label.text = On ? "FX ON" : "FX OFF";
    }
}