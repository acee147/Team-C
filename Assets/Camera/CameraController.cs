using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("追従対象")]
    public Transform target; 

    [Header("カメラの滑らかさ")]
    [Range(0.01f, 1f)] public float smoothSpeed = 0.5f; // ガチで好みだからいらなかったら消して

    [Header("カメラのオフセット")]
    public Vector3 offset = new Vector3(0, 0, -10); // 2DゲームなのでZ軸はマイナスにして手前に配置

    void Start()
    {
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                target = player.transform;
            }
        }
    }

    // 画面のガタつき防止
    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;

        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

        transform.position = smoothedPosition;
    }
}