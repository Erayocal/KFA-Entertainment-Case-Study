using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHealth = 100f;
    public float iFrameDuration = 1.5f;

    [Header("Animation")]
    public Animator animator;
    public string iFrameAnimationName = "PlayerHit";

    private float currentHealth;
    private bool isInvulnerable = false;
    private float iFrameTimer = 0f;

    void Start()
    {
        currentHealth = maxHealth;

        if (animator == null)
            animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (isInvulnerable)
        {
            iFrameTimer -= Time.deltaTime;
            if (iFrameTimer <= 0f)
            {
                EndIFrames();
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (isInvulnerable) return;

        if (other.CompareTag("Enemy"))
        {
            EnemyDamage enemyDamage = other.GetComponent<EnemyDamage>();
            float damage = enemyDamage ? enemyDamage.damage : 10f;
            TakeDamage(damage);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (isInvulnerable) return;

        if (collision.gameObject.CompareTag("Enemy"))
        {
            EnemyDamage enemyDamage = collision.gameObject.GetComponent<EnemyDamage>();
            float damage = enemyDamage ? enemyDamage.damage : 10f;
            TakeDamage(damage);
        }
    }

    public void TakeDamage(float damage)
    {
        if (isInvulnerable) return;

        currentHealth -= damage;
        StartIFrames();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void StartIFrames()
    {
        isInvulnerable = true;
        iFrameTimer = iFrameDuration;

        // I-Frame animasyonunu
        if (animator != null)
        {
            animator.Play(iFrameAnimationName);
        }
    }

    void EndIFrames()
    {
        isInvulnerable = false;
        
    }

    void Die()
    {
        Debug.Log("Player Died!");
        gameObject.SetActive(false);
    }

    // Public getter'lar UI için
    public float GetCurrentHealth() { return currentHealth; }
    public float GetHealthPercentage() { return currentHealth / maxHealth; }
    public bool IsInvulnerable() { return isInvulnerable; }
}