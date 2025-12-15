using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] private int points = 10;
    [SerializeField] private AudioClip collectSound;
    [SerializeField] private LayerMask playerLayer;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if ((playerLayer.value & (1 << other.gameObject.layer)) != 0)
        {
            GameManager.Instance.AddScore(points);
            if (collectSound != null)
                AudioSource.PlayClipAtPoint(collectSound, transform.position);
            Destroy(gameObject);
        }
    }
} 