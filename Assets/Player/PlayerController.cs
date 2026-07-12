using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private PlayerStatus status;

    [Header("çUåÇê›íË")]
    public GameObject bulletPrefab;
    public Transform[] firePoints;
    public float bulletSize = 1f; // íeÇÃëÂÇ´Ç≥Åi1ÇæÇ∆îné≠Ç≈Ç©Ç¢Åj

    private float nextFireTime = 0f;

    void Start()
    {
        status = GetComponent<PlayerStatus>();
    }

    void Update()
    {
        if (status == null) return;

        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");
        Vector3 moveDirection = new Vector3(moveX, moveY, 0).normalized;
        transform.position += moveDirection * status.GetFinalMoveSpeed() * Time.deltaTime;

        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0f;
        Vector3 lookDirection = mousePosition - transform.position;
        float angle = Mathf.Atan2(lookDirection.y, lookDirection.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle - 90f, Vector3.forward);

        if (Time.time >= nextFireTime)
        {
            FireBullets();
            nextFireTime = Time.time + status.GetFinalFireRate();
        }
    }

    void FireBullets()
    {
        if (bulletPrefab == null || firePoints.Length == 0) return;

        foreach (Transform t in firePoints)
        {
            GameObject bullet = Instantiate(bulletPrefab, t.position, t.rotation);
            BulletController bulletScript = bullet.GetComponent<BulletController>();

            if (bulletScript != null)
            {
                bulletScript.Setup(
                    status.GetFinalBulletSpeed(),
                    bulletSize,
                    status.GetFinalPierce(),
                    status.GetFinalDamage()
                );
            }
        }
    }
}