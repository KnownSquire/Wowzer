using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float moveSpeed = 5f;
    public Rigidbody2D rb;
    public delegate void ItemCollected(FlowerCollectible flower);
    public event ItemCollected OnItemCollected;

    Vector2 moveInput;

    void Update()
    {
        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");
    }

    private void FixedUpdate()
    {
        rb.MovePosition(rb.position + moveInput * moveSpeed * Time.fixedDeltaTime);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        FlowerCollectible flower =
            other.GetComponentInParent<FlowerCollectible>();

        if (flower == null)
            return;

        Debug.Log("Touching flower. Is ripe: " + flower.IsRipe);

        if (flower.IsRipe)
        {
            Debug.Log("Collecting flower!");

            OnItemCollected?.Invoke(flower);
            Destroy(flower.gameObject);
        }
    }
}
