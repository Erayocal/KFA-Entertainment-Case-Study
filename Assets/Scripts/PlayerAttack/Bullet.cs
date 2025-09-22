using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("Bullet Settings")]
    public float damage = 10f;
    public float lifeTime = 3f;

    [Header("Visual Settings")]
    public bool faceMovementDirection = true;
    public bool alwaysFaceCamera = false;
    public Vector3 spriteForwardOffset = Vector3.zero; // Sprite'ýn önünü ayarlamak için

    private float timer;
    private PlayerAttack playerAttack;
    private Camera mainCamera;
    private Vector3 lastPosition;
    private Vector3 movementDirection;

    void OnEnable()
    {
        timer = 0f;
        lastPosition = transform.position;

        // Ana kamerayý bul
        if (mainCamera == null)
            mainCamera = Camera.main;
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= lifeTime)
        {
            ReturnToPool();
            return;
        }

        HandleRotation();
    }

    void HandleRotation()
    {
        if (alwaysFaceCamera && mainCamera != null)
        {
            FaceCamera();
        }
        else if (faceMovementDirection)
        {
            FaceMovementDirection();
        }

        lastPosition = transform.position;
    }

    void FaceCamera()
    {
        Vector3 directionToCamera = mainCamera.transform.position - transform.position;
        directionToCamera.Normalize();
        directionToCamera.y = 0;

        if (directionToCamera != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(-directionToCamera);
            transform.rotation = targetRotation;
        }
    }

    void FaceMovementDirection()
    {
        Vector3 currentMovement = transform.position - lastPosition;

        if (currentMovement.magnitude > 0.01f)
        {
            movementDirection = currentMovement.normalized;
            Quaternion targetRotation = Quaternion.LookRotation(movementDirection);

           
            targetRotation *= Quaternion.Euler(spriteForwardOffset);

            transform.rotation = targetRotation;
        }
    }

    public void SetPlayerAttack(PlayerAttack pa)
    {
        playerAttack = pa;
    }

    void OnTriggerEnter(Collider other)
    {
        HandleCollision(other.gameObject);
    }

    void OnCollisionEnter(Collision collision)
    {
        HandleCollision(collision.gameObject);
    }

    void HandleCollision(GameObject hitObject)
    {
        if (((1 << hitObject.layer) & playerAttack.enemyLayer) != 0)
        {
            EnemyHealth enemyHealth = hitObject.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
            }

            ReturnToPool();
        }
        else if (hitObject.CompareTag("Obstacle"))
        {
            ReturnToPool();
        }
    }

    void ReturnToPool()
    {
        if (playerAttack != null)
        {
            playerAttack.ReturnBulletToPool(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}