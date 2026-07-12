using UnityEngine;

public class PlayerStatus : MonoBehaviour
{
    [System.Serializable]
    public struct WeaponBaseStats
    {
        public float baseDamage;
        public float baseFireRate;
        public float baseBulletSpeed;
    }

    [Header("現在の武器の基礎ステータス")]
    public WeaponBaseStats currentWeapon;

    [Header("プレイヤーの強化ステータス（レベルアップで加算）")]
    public float statMoveSpeed = 5f;
    public int statPierce = 1;
    [Range(0.1f, 3f)] public float statFireRateMult = 1f;
    public float statDamageMult = 1f;
    public float statBulletSpeedMult = 1f;

    [Header("HP・生存系")]
    public float maxHp = 100f;
    public float currentHp;
    public float regenAmount = 1f;
    public float regenInterval = 1f;

    [Header("レベル・経験値設定")]
    public int currentLevel = 1;
    public int currentExp = 0;
    public int expToNextLevel = 10;
    public float magnetRadius = 3f;

    private float nextRegenTime = 0f;

    void Start()
    {
        currentHp = maxHp;
    }

    void Update()
    {
        if (currentHp < maxHp && Time.time >= nextRegenTime)
        {
            currentHp = Mathf.Min(currentHp + regenAmount, maxHp);
            nextRegenTime = Time.time + regenInterval;
        }

        CheckMagnet();
    }

    void CheckMagnet()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, magnetRadius);
        foreach (Collider2D col in colliders)
        {
            if (col.CompareTag("Gem"))
            {
                Gem gem = col.GetComponent<Gem>();
                if (gem != null)
                {
                    gem.StartAttraction(transform);
                }
            }
        }
    }

    public void AddExperience(int amount)
    {
        currentExp += amount;
        if (currentExp >= expToNextLevel)
        {
            LevelUp();
        }
    }

    void LevelUp()
    {
        currentExp -= expToNextLevel;
        currentLevel++;
        expToNextLevel = Mathf.RoundToInt(expToNextLevel * 1.5f);
        Debug.Log("レベルアップ！ 現在のレベル: " + currentLevel);
    }

    public float GetFinalMoveSpeed() => statMoveSpeed;
    public int GetFinalPierce() => statPierce;
    public float GetFinalFireRate() => currentWeapon.baseFireRate * statFireRateMult;
    public float GetFinalDamage() => currentWeapon.baseDamage * statDamageMult;
    public float GetFinalBulletSpeed() => currentWeapon.baseBulletSpeed * statBulletSpeedMult;

    public void TakeDamage(float damage)
    {
        currentHp -= damage;
        if (currentHp <= 0)
        {
            currentHp = 0;
            Debug.Log("プレイヤーが倒れました（ゲームオーバー処理へ）");
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, magnetRadius);
    }
}