using UnityEngine;

// 敌人类型枚举
public enum EnemyType { Chaser, Tank, Boss }
// 攻击方式枚举
public enum EnemyAttackType { Contact, Shoot, Circle, Boss }

[CreateAssetMenu(fileName = "NewEnemy", menuName = "Game/EnemyData")]
public class EnemyData : ScriptableObject
{
    public string enemyName;       // 显示名，如"追逐者""重装兵"
    public EnemyType enemyType;    // 敌人类型
    public int maxHealth;          // 最大生命值
    public float speed;            // 追击速度
    public float patrolSpeed;      // 巡逻速度
    public float detectionRange;   // 检测玩家距离
    public int damage;             // 碰撞时对玩家伤害
    public int scoreValue;         // 击杀得分
    public Color tintColor = Color.white;  // 精灵颜色
    [Header("掉落")]
    public WeaponType weaponToDrop;             // 掉落的武器类型（None=不掉）
    public float fragmentDropChance = 0.08f;   // 碎片掉落概率
    public int fragmentDropMin = 1;             // 最少掉几个
    public int fragmentDropMax = 1;             // 最多掉几个
    [Header("攻击")]
    public EnemyAttackType attackType;     // 攻击方式
    public float attackCooldown = 0.7f;    // 攻击间隔（秒）
    public float bulletSpeed = 15f;        // 子弹速度
    public int bulletDamage = 1;           // 子弹伤害
    public GameObject warningPrefab;       // 预警圈预制体（Tank/Boss用）
}
