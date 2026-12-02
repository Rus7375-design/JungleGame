using UnityEngine;

public class Juice : MonoBehaviour
{
    static Juice I;

    [Header("Particle prefabs (Looping off, Stop Action: Destroy)")]
    [SerializeField] ParticleSystem hitFx, deathFx, hurtFx, pickupFx, landFx, explosionFx;

    [Header("On the same object")]
    [SerializeField] CameraShake shake;
    [SerializeField] HitStop hitStop;

    void Awake() { I = this; }
    void OnDestroy() { if (I == this) I = null; }

    static bool Ready => I != null && JuiceSwitch.On;

    static void Spawn(ParticleSystem fx, Vector3 pos)
    {
        if (fx == null) return;
        pos.z = 0f;
        Instantiate(fx, pos, Quaternion.identity);
    }

    public static void EnemyHit(Vector3 p)   { if (!Ready) return; Spawn(I.hitFx, p); }
    public static void EnemyDeath(Vector3 p) { if (!Ready) return; Spawn(I.deathFx, p); I.shake.Shake(0.15f, 0.12f); I.hitStop.Freeze(0.05f); }
    public static void PlayerHurt(Vector3 p) { if (!Ready) return; Spawn(I.hurtFx, p); I.shake.Shake(0.25f, 0.2f); I.hitStop.Freeze(0.06f); }
    public static void Pickup(Vector3 p)     { if (!Ready) return; Spawn(I.pickupFx, p); }
    public static void Land(Vector3 p)       { if (!Ready) return; Spawn(I.landFx, p); }
    public static void Explosion(Vector3 p)  { if (!Ready) return; Spawn(I.explosionFx, p); I.shake.Shake(0.3f, 0.25f); }
}