using UnityEngine;

/// <summary>
/// Attach to wall objects to provide bouncy physics interaction.
/// </summary>
public class WallBouncer : MonoBehaviour
{
    [SerializeField] private float m_bounceMultiplier = 1.2f;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.GetComponent<HeroBall>() != null)
        {
            Rigidbody2D rb = collision.gameObject.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                Vector2 normal = collision.contacts[0].normal;
                Vector2 velocity = rb.linearVelocity;
                Vector2 reflected = Vector2.Reflect(velocity, normal) * m_bounceMultiplier;
                rb.linearVelocity = reflected;
            }
        }
    }
}
