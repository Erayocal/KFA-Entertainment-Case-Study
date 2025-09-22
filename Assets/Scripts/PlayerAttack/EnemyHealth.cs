using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    private float currentHealth;
    [SerializeField] private Animator animator;
    [SerializeField] private AudioSource enemySound;

    void Start()
    {
        currentHealth = maxHealth;

        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    void OnEnable()
    {

        currentHealth = maxHealth;
        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (animator != null)
        {
            animator.StopPlayback();
            animator.enabled = false;
            animator.enabled = true;
        }
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (enemySound != null)
            enemySound.Play();

        if (animator != null)
        {
            animator.SetTrigger("Hit");
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {

        enemySound.Play();
        animator.SetTrigger("Hit");
        Destroy(gameObject);
    }
}