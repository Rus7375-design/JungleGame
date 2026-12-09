using System;
using System.Collections.Generic;
using GoogleMobileAds.Api;
using UnityEngine;
using UnityEngine.SceneManagement;
using GoogleMobileAds.Ump.Api;

public class Ads : MonoBehaviour
{
    public static Ads I { get; private set; }

    const string BannerId = "ca-app-pub-3940256099942544/6300978111";
    const string InterId  = "ca-app-pub-3940256099942544/1033173712";
    const string RewardId = "ca-app-pub-3940256099942544/5224354917";
    const float InterGap = 180f;  

    InterstitialAd inter;
    RewardedAd rewarded;
    BannerView banner;
    Action afterInter;
    float lastFullscreen = -999f;
    bool ready;
    bool initStarted;
    readonly Queue<Action> main = new Queue<Action>();

    public bool RewardedReady => ready && rewarded != null && rewarded.CanShowAd();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (I != null) return;
        GameObject go = new GameObject("Ads");
        DontDestroyOnLoad(go);
        I = go.AddComponent<Ads>();
    }

    void Start()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;

        ConsentRequestParameters request = new ConsentRequestParameters();
        ConsentInformation.Update(request, error => Post(() => OnConsentUpdated(error)));
    }

    void OnConsentUpdated(FormError error)
    {
        if (error != null)
        {
        Debug.LogWarning("Consent update: " + error.Message);
            TryInit();     
            return;
        }

        ConsentForm.LoadAndShowConsentFormIfRequired(formError => Post(() =>
        {
            if (formError != null) Debug.LogWarning("Consent form: " + formError.Message);
            TryInit();
        }));
    }

    void TryInit()
    {
        if (initStarted || !ConsentInformation.CanRequestAds()) return;
        initStarted = true;

        MobileAds.Initialize(_ => Post(() =>
        {
            ready = true;
            LoadInter();
            LoadRewarded();
            ApplyBanner(SceneManager.GetActiveScene().name);
        }));
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        if (I == this) I = null;
    }

    void Post(Action a) { lock (main) main.Enqueue(a); }

    void Update()
    {
        while (true)
        {
            Action a;
            lock (main) { if (main.Count == 0) break; a = main.Dequeue(); }
            a();
        }
    }

    void OnSceneLoaded(Scene s, LoadSceneMode m) { ApplyBanner(s.name); }

    void ApplyBanner(string scene)
    {
        if (!ready) return;
        if (scene == "MainMenu") ShowBanner(); else HideBanner();
    }

    void ShowBanner()
    {
        if (banner != null) return;
        banner = new BannerView(BannerId, AdSize.Banner, AdPosition.Bottom);
        banner.LoadAd(new AdRequest());
    }

    void HideBanner()
    {
        if (banner == null) return;
        banner.Destroy();
        banner = null;
    }

    void LoadInter()
    {
        InterstitialAd.Load(InterId, new AdRequest(), (ad, error) =>
        {
            if (error != null || ad == null) { Post(() => Invoke(nameof(LoadInter), 30f)); return; }
            ad.OnAdFullScreenContentClosed += () => Post(OnInterClosed);
            ad.OnAdFullScreenContentFailed += e => Post(OnInterClosed);
            Post(() => inter = ad);
        });
    }

    void OnInterClosed()
    {
        FullscreenDone();
        inter = null;
        Action d = afterInter;
        afterInter = null;
        d?.Invoke();
        LoadInter();
    }

    public void ShowInterstitial(Action done)
    {
        bool allowed = ready && inter != null && inter.CanShowAd()
                       && Time.realtimeSinceStartup - lastFullscreen >= InterGap;
        if (!allowed) { done?.Invoke(); return; }
        afterInter = done;
        AudioListener.pause = true;
        inter.Show();
    }
    void LoadRewarded()
    {
        RewardedAd.Load(RewardId, new AdRequest(), (ad, error) =>
        {
            if (error != null || ad == null) { Post(() => Invoke(nameof(LoadRewarded), 30f)); return; }
            Post(() => rewarded = ad);
        });
    }

    public void ShowRewarded(Action onReward)
    {
        if (!RewardedReady) return;
        RewardedAd ad = rewarded;
        rewarded = null;
        bool earned = false;
        ad.OnAdFullScreenContentClosed += () => Post(() =>
        {
            FullscreenDone();
            if (earned) onReward?.Invoke();  
            LoadRewarded();
        });
        ad.OnAdFullScreenContentFailed += e => Post(() => { FullscreenDone(); LoadRewarded(); });
        AudioListener.pause = true;
        ad.Show(reward => earned = true);
    }

    void FullscreenDone()
    {
        AudioListener.pause = false;
        lastFullscreen = Time.realtimeSinceStartup;   
    }
}