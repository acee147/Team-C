using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [Header("敵ステータス")]
    public float hp = 10f;
    public float moveSpeed = 3f;
    public float attackDamage = 10f;

    [Header("ドロップ設定")]
    public GameObject gemPrefab;

    [Header("移動の硬さ")]
    public float acceleration = 5f;

    private Transform playerTransform;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearDamping = 5f;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) playerTransform = player.transform;
    }

    void FixedUpdate()
    {
        if (playerTransform == null) return;

        Vector2 targetDirection = (playerTransform.position - transform.position).normalized;
        Vector2 targetVelocity = targetDirection * moveSpeed;

        rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, targetVelocity, acceleration * Time.fixedDeltaTime);
    }

    public void TakeDamage(float damage)
    {
        hp -= damage;
        if (hp <= 0) Die();
    }

    public void AddKnockback(Vector2 direction, float force)
    {
        if (rb != null)
        {
            rb.AddForce(direction * force, ForceMode2D.Impulse);
        }
    }

    void Die()
    {
        if (gemPrefab != null)
        {
            Instantiate(gemPrefab, transform.position, Quaternion.identity);
        }
        Destroy(gameObject);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerStatus playerStatus = collision.gameObject.GetComponent<PlayerStatus>();
            if (playerStatus != null) playerStatus.TakeDamage(attackDamage * Time.deltaTime);
        }
    }
}