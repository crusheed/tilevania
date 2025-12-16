using System;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyMovements : MonoBehaviour
{
    [SerializeField] private float movementSpeed;
    private Rigidbody2D rb;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        rb.linearVelocity = new Vector2(movementSpeed, rb.linearVelocity.y);
    }


    private void OnTriggerExit2D(Collider2D other)
    {
        ChangeDirection();
        Debug.Log(other.gameObject.name);
    }

    private void ChangeDirection()
    {
        movementSpeed *= -1;
        Vector2 localScale = transform.localScale;
        localScale.x *= -1;
        transform.localScale = localScale;
    }
}