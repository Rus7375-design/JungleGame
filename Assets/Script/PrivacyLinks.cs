using GoogleMobileAds.Ump.Api;
using UnityEngine;
using UnityEngine.UI;

public class PrivacyLinks : MonoBehaviour
{
    [SerializeField] string policyUrl = "https://rus7375-design.github.io/junglegame-privacy/";
    [SerializeField] Button privacyOptionsButton;

    void Update()
    {
        if (privacyOptionsButton != null)
            privacyOptionsButton.gameObject.SetActive(
                ConsentInformation.PrivacyOptionsRequirementStatus
                == PrivacyOptionsRequirementStatus.Required);
    }

    public void OpenPolicy() { Application.OpenURL(policyUrl); }

    public void OpenPrivacyOptions()
    {
        ConsentForm.ShowPrivacyOptionsForm(error =>
        {
            if (error != null) Debug.LogWarning("Privacy options: " + error.Message);
        });
    }
}