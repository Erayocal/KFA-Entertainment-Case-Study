using UnityEngine;
using System.Collections.Generic;

public class PlayerAttack : MonoBehaviour
{
    [Header("General")]
    public LayerMask enemyLayer;
    public float attackRange = 15f;
    public Transform firePoint;

    [Header("Weapon 1 - Rapid Fire")]
    public GameObject bulletPrefab;
    public float bulletSpeed = 15f;
    public float fireRate = 0.2f;
    private float fireCooldown = 0f;

    [Header("Weapon 2 - AOE Attack")]
    public float aoeDamage = 30f;
    public float aoeRadius = 5f;
    public float aoeCooldownTime = 3f;
    private float aoeCooldown = 0f;

    [Header("Object Pooling")]
    public int poolSize = 20;
    private Queue<GameObject> bulletPool;

    private int currentWeapon = 1;
    private bool autoAttack = true;
    [SerializeField] private AudioSource attackSound;
    [SerializeField] private GameObject aoeArea;


    void Start()
    {
        InitializeBulletPool();
        
        fireCooldown = fireRate;
        aoeCooldown = aoeCooldownTime;
    }

    void Update()
    {
        HandleInput();

        if (autoAttack)
        {
            if (currentWeapon == 1)
                UseRapidFire();
            else if (currentWeapon == 2)
                UseAOE();
        }

        UpdateCooldowns();
    }

    void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            currentWeapon = (currentWeapon == 1) ? 2 : 1;

            if (currentWeapon == 1)
            {
                aoeArea.SetActive(false);
            }
            else { aoeArea.SetActive(true); }
        }

        if (Input.GetKeyDown(KeyCode.T))
        {
            autoAttack = !autoAttack;
        }

        if (!autoAttack)
        {
            if (Input.GetMouseButton(0) && currentWeapon == 1)
                UseRapidFire();
            else if (Input.GetMouseButtonDown(1) && currentWeapon == 2)
                UseAOE();
        }
    }

    void UpdateCooldowns()
    {
        fireCooldown -= Time.deltaTime;
        aoeCooldown -= Time.deltaTime;
    }

    void InitializeBulletPool()
    {
        bulletPool = new Queue<GameObject>();

        for (int i = 0; i < poolSize; i++)
        {
            GameObject bullet = Instantiate(bulletPrefab);
            bullet.SetActive(false);

            
            Rigidbody rb = bullet.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }

            bulletPool.Enqueue(bullet);
        }
    }

    GameObject GetPooledBullet()
    {
        if (bulletPool.Count > 0)
        {
            GameObject bullet = bulletPool.Dequeue();
            bullet.SetActive(true);

            
            Rigidbody rb = bullet.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }

            return bullet;
        }

        return Instantiate(bulletPrefab);
    }

    public void ReturnBulletToPool(GameObject bullet)
    {
        bullet.SetActive(false);
        bullet.transform.position = Vector3.zero;

        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.Sleep();
        }

        bulletPool.Enqueue(bullet);
    }

    void UseRapidFire()
    {
     
        if (fireCooldown > 0f) return;

        Collider[] hits = Physics.OverlapSphere(transform.position, attackRange, enemyLayer);
        if (hits.Length == 0)
        {
            // Debug için
            Debug.Log("Menzilde düşman yok, ateş etmiyor");
            return;
        }

        Transform target = null;
        float closestDistance = float.MaxValue;
        Vector3 targetPosition = Vector3.zero;

        foreach (Collider hit in hits)
        {
            float distance = Vector3.Distance(transform.position, hit.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                target = hit.transform;
                targetPosition = hit.bounds.center;
            }
        }

        if (target == null)
        {
            Debug.Log("Hedef bulunamadı");
            return;
        }

        if (attackSound != null)
            attackSound.Play();

       
        GameObject bullet = GetPooledBullet();
        if (bullet == null)
        {
            Debug.LogWarning("Mermi alınamadı!");
            return;
        }

      
        bullet.transform.position = firePoint.position;

       
        Vector3 direction = (targetPosition - firePoint.position).normalized;

       
        if (direction == Vector3.zero)
        {
            Debug.LogWarning("Yön hesaplanamadı!");
            ReturnBulletToPool(bullet);
            return;
        }

        
        bullet.transform.rotation = Quaternion.LookRotation(direction);

        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = direction * bulletSpeed;
        }

        Bullet bulletScript = bullet.GetComponent<Bullet>();
        if (bulletScript != null)
        {
            bulletScript.SetPlayerAttack(this);
        }

     
        fireCooldown = fireRate;

    }

    void UseAOE()
    {
        if (aoeCooldown > 0f) return;

        Collider[] hits = Physics.OverlapSphere(transform.position, attackRange, enemyLayer);
        if (hits.Length == 0) return;

        foreach (Collider enemy in hits)
        {
            EnemyHealth enemyHealth = enemy.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(aoeDamage);
            }
        }

        aoeCooldown = aoeCooldownTime;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, aoeRadius);
    }
}