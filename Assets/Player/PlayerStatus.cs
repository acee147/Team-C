using UnityEngine;

public class PlayerStatus : MonoBehaviour
{
    [System.Serializable]
    public struct WeaponBaseStats
    {
        public float baseDamage;
        public float baseFireRate; // 数値が小さいほど速い（リロード時間）
        public float baseBulletSpeed;
    }

    [Header("現在の武器の基礎ステータス")]
    public WeaponBaseStats currentWeapon;

    [Header("プレイヤーの強化ステータス（レベルアップで加算）")]
    public float statMoveSpeed = 5f;
    public int statPierce = 1;
    [Range(0.1f, 3f)] public float statFireRateMult = 1f; // 1.0で等倍。小さくなるほど高速連射
    public float statDamageMult = 1f;
    public float statBulletSpeedMult = 1f;

    [Header("HP・生存系")]
    public float maxHp = 100f;
    public float currentHp;
    public float regenAmount = 1f; // 1秒あたりの回復量
    public float regenInterval = 1f; // 回復の頻度（秒）

    private float nextRegenTime = 0f;

    void Start()
    {
        currentHp = maxHp;
    }

    void Update()
    {
        // 自動回復の処理
        if (currentHp < maxHp && Time.time >= nextRegenTime)
        {
            currentHp = Mathf.Min(currentHp + regenAmount, maxHp);
            nextRegenTime = Time.time + regenInterval;
        }
    }

    // 他のスクリプトから最終ステータスを取得するための関数 
    public float GetFinalMoveSpeed() => statMoveSpeed;
    public int GetFinalPierce() => statPierce;
    public float GetFinalFireRate() => currentWeapon.baseFireRate * statFireRateMult;
    public float GetFinalDamage() => currentWeapon.baseDamage * statDamageMult;
    public float GetFinalBulletSpeed() => currentWeapon.baseBulletSpeed * statBulletSpeedMult;

    // ダメージを受ける処理
    public void TakeDamage(float damage)
    {
        currentHp -= damage;
        if (currentHp <= 0)
        {
            currentHp = 0;
            Debug.Log("プレイヤーが倒れました（ゲームオーバー処理へ）");
        }
    }
}