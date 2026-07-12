using UnityEngine;

public class Gem : MonoBehaviour
{
    public int expValue = 1;
    public float magnetSpeed = 8f;
    private Transform playerTransform;
    private bool isAttracted = false;

    void Update()
    {
        if (isAttracted && playerTransform != null)
        {
            transform.position = Vector3.MoveTowards(transform.position, playerTransform.position, magnetSpeed * Time.deltaTime);
        }
    }

    public void StartAttraction(Transform player)
    {
        playerTransform = player;
        isAttracted = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerStatus playerStatus = collision.GetComponent<PlayerStatus>();
            if (playerStatus != null)
            {
                playerStatus.AddExperience(expValue);
                Destroy(gameObject);
            }
        }
    }
}