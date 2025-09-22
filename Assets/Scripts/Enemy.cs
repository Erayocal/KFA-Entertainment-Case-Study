using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed = 3f;
    public Transform[] path;
    private int currentPoint = 0;

    private ObjectPool pool;

    public void SetPool(ObjectPool objectPool)
    {
        pool = objectPool;
    }

    void Update()
    {
        if (path == null || path.Length == 0) return;

        Transform target = path[currentPoint];
        Vector3 dir = (target.position - transform.position).normalized;
        transform.position += dir * speed * Time.deltaTime;

        if (Vector3.Distance(transform.position, target.position) < 0.1f)
        {
            currentPoint++;
            if (currentPoint >= path.Length)
            {
                // Yol bitti, düþmaný geri gönder
                pool.ReturnToPool(gameObject);
            }
        }
    }

    public void ResetEnemy()
    {
        currentPoint = 0;
    }
}
