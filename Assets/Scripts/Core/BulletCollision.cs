using UnityEngine;

public class BulletCollision : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            // Destroy enemy and return bullet to pool
            Destroy(other.gameObject);
            GameManager.Instance.BulletPool.ReturnObject(gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Invoke(nameof(Deactivate), 1f);
    }

    private void OnBecameInvisible()
    {
        Deactivate();
    }

    private void Deactivate()
    {
        if (gameObject.activeSelf)
            GameManager.Instance.BulletPool.ReturnObject(gameObject);
    }

    private void OnEnable()
    {
        CancelInvoke();
    }
}
