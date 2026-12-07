using UnityEngine;

public class Bullet : MonoBehaviour
{
    public ProjectileStats stats;
    Rigidbody2D rb;

    void Awake() { rb = GetComponent<Rigidbody2D>(); }

    void OnEnable()
    {
        rb.linearVelocity = transform.right * stats.speed;
        Invoke(nameof(Despawn), stats.lifetime);
    }

    void OnDisable() { CancelInvoke(); }

    void Despawn()
    {
        if (TryGetComponent(out PooledObject p)) p.Release();
        else Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ground"))
        {
            Despawn();
        }
        else if (other.TryGetComponent(out Hazard hazard))
        {
            hazard.OnShot();
            Despawn();
        }
        else if (other.TryGetComponent(out Boss boss))
        {
            boss.TakeHit();
            Despawn();
        }
        else if (other.TryGetComponent(out Patrol patrol))
        {
            patrol.OnShot();
            Despawn();
        }
        else if (other.TryGetComponent(out EnemyShooter shooter))
        {
            shooter.OnShot();
            Despawn();
        }
        else if (other.TryGetComponent(out Charger charger))
        {
            charger.OnShot();
            Despawn();
        }
    }
}