using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [System.Serializable]
    public struct EnemyWaveData
    {
        public string waveName;
        public GameObject enemyPrefab;
        public float spawnInterval; // 何秒に1体出すか
        public float minTime;       // このウェーブが始まるゲーム開始からの秒数
        public float maxTime;       // このウェーブが終わる秒数
    }

    [Header("敵のプレハブと出現スケジュール")]
    public EnemyWaveData[] waves;

    [Header("スポーン範囲の設定")]
    public Transform playerTransform;
    public float minSpawnRadius = 12f; // 画面内に入らない最低距離
    public float maxSpawnRadius = 18f; // 離れすぎない最大距離

    private float[] nextSpawnTimes;
    private float elapsedTime = 0f;

    void Start()
    {
        if (playerTransform == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) playerTransform = player.transform;
        }

        // 各ウェーブのタイマーを初期化
        nextSpawnTimes = new float[waves.Length];
        for (int i = 0; i < waves.Length; i++)
        {
            nextSpawnTimes[i] = waves[i].minTime;
        }
    }

    void Update()
    {
        if (playerTransform == null) return;

        elapsedTime += Time.deltaTime;

        for (int i = 0; i < waves.Length; i++)
        {
            EnemyWaveData wave = waves[i];

            // 現在の時間が、このウェーブの出現時間内かどうか
            if (elapsedTime >= wave.minTime && elapsedTime <= wave.maxTime)
            {
                if (elapsedTime >= nextSpawnTimes[i])
                {
                    SpawnEnemy(wave.enemyPrefab);
                    nextSpawnTimes[i] = elapsedTime + wave.spawnInterval;
                }
            }
        }
    }

    void SpawnEnemy(GameObject prefab)
    {
        if (prefab == null) return;

        // プレイヤーの周りのランダムな方向を計算
        float randomAngle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
        Vector2 spawnDirection = new Vector2(Mathf.Cos(randomAngle), Mathf.Sin(randomAngle));

        // 画面外の距離を決定
        float randomDistance = Random.Range(minSpawnRadius, maxSpawnRadius);
        Vector3 spawnPosition = playerTransform.position + (Vector3)(spawnDirection * randomDistance);

        Instantiate(prefab, spawnPosition, Quaternion.identity);
    }
}