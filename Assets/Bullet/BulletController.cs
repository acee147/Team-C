using UnityEngine;

public class BulletController : MonoBehaviour
{
    private float speed;
    private int pierceCount;
    private float damage;
    private float lifeTime = 3f;

    public float knockbackForce = 15f;

    public void Setup(float bulletSpeed, float size, int pierce, float finalDamage)
    {
        speed = bulletSpeed;
        pierceCount = pierce;
        damage = finalDamage;
        transform.localScale = Vector3.one * size;
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.Translate(Vector2.up * speed * Time.deltaTime);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            EnemyController enemy = collision.gameObject.GetComponent<EnemyController>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);

                Vector2 knockbackDirection = transform.up; 

                enemy.AddKnockback(knockbackDirection, knockbackForce);
            }

            pierceCount--;
            if (pierceCount < 0)
            {
                Destroy(gameObject);
            }
        }
    }
}