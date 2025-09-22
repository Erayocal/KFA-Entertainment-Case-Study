using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    [Header("Damage Settings")]
    public float damage = 20f;
    public bool damageOnce = false;

    private bool hasDealtDamage = false;

    void OnTriggerEnter(Collider other)
    {
        if (damageOnce && hasDealtDamage) return;

        if (other.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
                hasDealtDamage = true;
            }
        }
    }


    void OnEnable()
    {
        hasDealtDamage = false;
    }
}