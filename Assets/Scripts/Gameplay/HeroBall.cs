using UnityEngine;

public class HeroBall : MonoBehaviour
{
    private Rigidbody2D m_rb;
    private bool m_hasLaunched;
    private bool m_isLost;

    [SerializeField] private float m_bottomBoundary = -12f;

    private void Awake()
    {
        m_rb = GetComponent<Rigidbody2D>();
        m_rb.simulated = false;
    }

    public void Launch(Vector2 force)
    {
        if (m_hasLaunched) return;
        m_hasLaunched = true;
        m_rb.simulated = true;
        m_rb.AddForce(force, ForceMode2D.Impulse);
    }

    private void Update()
    {
        if (!m_hasLaunched || m_isLost) return;

        if (transform.position.y < m_bottomBoundary)
        {
            m_isLost = true;
            GameManager.Instance.BallLost();
            gameObject.SetActive(false);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            var enemy = collision.gameObject.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage();
            }
        }
    }
}
