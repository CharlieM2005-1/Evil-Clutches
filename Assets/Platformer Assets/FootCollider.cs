using UnityEngine;

public class FootCollider : MonoBehaviour
{
    private Rigidbody2D Player;
    public float jumpForce = 10f;
    public float bounceForce = 15f;
    public GameObject EnemySfx;
    void Start()
    {
        Player = GetComponentInParent<Rigidbody2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy") && Player.linearVelocity.y < 0)
        {
            Player.linearVelocity = new Vector2(Player.linearVelocity.x, jumpForce);
            if (collision.GetComponent<EnemyMovement>())
            {
                collision.GetComponent<EnemyMovement>().GotHit();
            }

        }
        if (collision.gameObject.CompareTag("Bounce"))
        {
            Player.linearVelocity = new Vector2(Player.linearVelocity.x, bounceForce);
        }
        if (collision.gameObject.CompareTag("Player"))
        {
            GameObject temp = Instantiate(EnemySfx, transform.position, Quaternion.identity);
            Destroy(temp, 1.0f);
        }
    }
}