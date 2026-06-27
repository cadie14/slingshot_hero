using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private int m_scoreValue = 100;
    [SerializeField] private int m_health = 1;
    [SerializeField] private GameObject m_destroyEffect;

    private SpriteRenderer m_spriteRenderer;

    private void Awake()
    {
        m_spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void TakeDamage()
    {
        m_health--;
        if (m_health <= 0)
        {
            Die();
        }
        else
        {
            // Flash effect
            StartCoroutine(FlashCoroutine());
        }
    }

    private void Die()
    {
        GameManager.Instance.AddScore(m_scoreValue);

        if (m_destroyEffect != null)
        {
            Instantiate(m_destroyEffect, transform.position, Quaternion.identity);
        }

        Destroy(gameObject);
    }

    private System.Collections.IEnumerator FlashCoroutine()
    {
        if (m_spriteRenderer != null)
        {
            Color original = m_spriteRenderer.color;
            m_spriteRenderer.color = Color.red;
            yield return new WaitForSeconds(0.1f);
            m_spriteRenderer.color = original;
        }
    }
}
