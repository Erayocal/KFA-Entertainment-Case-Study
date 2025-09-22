using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float rotationSpeed = 10f;
    [SerializeField] private SpriteRenderer spriteRenderer;

    private Rigidbody rb;
    private Vector3 moveDirection;

    [Header("Animation")]
    [SerializeField] private Animator animator;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotation;
    }

    void Update()
    {
        // Input
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        moveDirection = new Vector3(horizontal, 0f, vertical).normalized;

        
        bool isWalking = moveDirection.magnitude > 0;
        animator.SetBool("isWalking", isWalking);


        if (horizontal != 0)
            spriteRenderer.flipX = horizontal < 0;
    }

    void FixedUpdate()
    {
        rb.MovePosition(transform.position + moveDirection * moveSpeed * Time.fixedDeltaTime);
    }
    
}
