using UnityEngine;

public class EnemyBullet : MonoBehaviour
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
        if (other.CompareTag("Player"))
        {
            other.GetComponent<Health>().TakeDamage(stats.damage);
            Despawn();
        }
        else if (other.CompareTag("Ground"))
        {
            Despawn();
        }
    }
}