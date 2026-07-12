using UnityEngine;
using System.Collections; 

public class EnemyController : MonoBehaviour
{
    [Header("敵ステータス")]
    public float hp = 10f;
    public float moveSpeed = 3f;
    public float attackDamage = 10f;
    public int gemYield = 1;

    private Transform playerTransform;
    private Rigidbody2D rb;

    private bool isKnockback = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) playerTransform = player.transform;
    }

    void Update()
    {
        if (playerTransform == null) return;

        if (isKnockback) return;

        Vector2 direction = (playerTransform.position - transform.position).normalized;
        rb.linearVelocity = direction * moveSpeed;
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
            // すでに動いている速度を一度リセット
            rb.linearVelocity = Vector2.zero;

            // 衝撃を加える
            rb.AddForce(direction * force, ForceMode2D.Impulse);

            // コルーチンを開始して、一定時間移動を止める
            StartCoroutine(KnockbackTimer());
        }
    }


    private IEnumerator KnockbackTimer()
    {
        isKnockback = true;
        yield return new WaitForSeconds(0.1f);
        isKnockback = false;
    }

    void Die()
    {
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