using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class Player2D : MonoBehaviour
{
    public PlayerStats stats;
    public Animator gateAnimator;
    public string nextScene;
    Vector3 lastSafePos;
    public Vector3 LastSafePos => lastSafePos;

    Rigidbody2D rb;
    Animator anim;
    SpriteRenderer sr;
    Shooter shooter;

    Vector2 move;
    bool onGround;
    bool gateOpen;
    bool levelDone;
    int coinsTotal;
    int startCoins;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        shooter = GetComponent<Shooter>();
    }

    void Start()
    {
        coinsTotal = LevelLoader.Instance.Data.coinsRequired;
        startCoins = GameState.coins;
        GameState.available += coinsTotal;
        lastSafePos = transform.position;
    }

    void Update()
    {
        anim.SetFloat("Speed", Mathf.Abs(move.x));
        anim.SetBool("Grounded", onGround);

        if (move.x < 0) sr.flipX = false;
        else if (move.x > 0) sr.flipX = true;

        if (transform.position.y < stats.fallDeathY)
            GetComponent<Health>().GameOver();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(move.x * stats.speed, rb.linearVelocity.y);
    }

    public void OnMove(InputValue value)
    {
        move = value.Get<Vector2>();
    }

    public void OnJump(InputValue value)
    {
        if (value.isPressed) Jump();
    }

    public void OnFire()
    {
        Fire();
    }

    public void SetMoveX(float x)
    {
        move.x = x;
    }

    public void Fire()
    {
        if (Time.timeScale == 0f) return;
        shooter.Shoot();
    }

    public void Jump()
    {
        if (Time.timeScale == 0f) return;
        if (!onGround) return;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, stats.jumpForce);
        GameAudio.Play(GameAudio.Bank.jump);
        onGround = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Coin"))
        {
            Juice.Pickup(other.transform.position);
            Destroy(other.gameObject);
            GameState.coins++;
            GameState.score += LevelLoader.Instance.Data.scorePerCoin;
            GameAudio.Play(GameAudio.Bank.pickup);

            if (GameState.coins - startCoins >= coinsTotal)
            {
                gateOpen = true;
                if (gateAnimator != null) gateAnimator.SetBool("Open", true);
            }
        }

        if (other.CompareTag("Exit") && gateOpen && !levelDone)
        {
            levelDone = true;   
            SaveManager.Instance.LevelCompleted(LevelLoader.Instance.Data);
            GameAudio.Play(GameAudio.Bank.win, vary: false);            
            if (Ads.I != null) Ads.I.ShowInterstitial(() => SceneManager.LoadScene(nextScene));
                else SceneManager.LoadScene(nextScene);
        }
    }

    void OnCollisionStay2D(Collision2D other)
    {
        if (!other.gameObject.CompareTag("Ground")) return;

        foreach (ContactPoint2D c in other.contacts)
        {
            if (c.normal.y > 0.5f)
            {
                onGround = true;
                lastSafePos = transform.position;
                return;
            }
        }
    }

    void OnCollisionExit2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Ground")) onGround = false;
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Enemy"))
            GetComponent<Health>().TakeDamage(stats.contactDamage);

        if (other.gameObject.CompareTag("Ground")
            && Mathf.Abs(other.relativeVelocity.y) > 3f
            && other.GetContact(0).normal.y > 0.5f)
            Juice.Land(other.GetContact(0).point);
    }
}