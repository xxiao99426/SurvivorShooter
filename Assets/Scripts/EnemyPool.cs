using UnityEngine;
using System.Collections.Generic;

// 池子的一条配置项：什么敌人 + 什么预制体 + 池多大
[System.Serializable]
public class EnemyPoolEntry
{
    public EnemyData enemyData;
    public GameObject prefab;
    public int poolSize = 10;
}

public class EnemyPool : MonoBehaviour
{
    [SerializeField] private List<EnemyPoolEntry> poolEntries;
    private Dictionary<EnemyType, List<GameObject>> pools;

    private void Awake()
    {
        pools = new Dictionary<EnemyType, List<GameObject>>();

        foreach (var entry in poolEntries)
        {
            List<GameObject> list = new List<GameObject>();
            for (int i = 0; i < entry.poolSize; i++)
            {
                GameObject enemy = Instantiate(entry.prefab);
                enemy.SetActive(false);
                list.Add(enemy);
            }
            pools[entry.enemyData.enemyType] = list;
        }
    }

    public GameObject GetEnemy(EnemyData data)
    {
        if (data == null)
        {
            Debug.LogError("EnemyPool.GetEnemy: data 为空");
            return null;
        }

        List<GameObject> list;
        if (!pools.TryGetValue(data.enemyType, out list))
        {
            Debug.LogError("EnemyPool 没找到类型 " + data.enemyType + " 的池子，检查 poolEntries");
            return null;
        }

        if (list.Count > 0)
        {
            GameObject enemy = list[list.Count - 1];
            list.RemoveAt(list.Count - 1);
            return enemy;
        }
        else
        {
            // 池子用光，临时多生成一个
            Debug.LogWarning("EnemyPool " + data.enemyType + " 池子不够，临时扩容");
            // 从 poolEntries 找到对应预制体
            foreach (var entry in poolEntries)
            {
                if (entry.enemyData.enemyType == data.enemyType)
                {
                    GameObject enemy = Instantiate(entry.prefab);
                    return enemy;
                }
            }
            return null;
        }
    }

    public void ReturnEnemy(GameObject enemy)
    {
        EnemyChaser chaser = enemy.GetComponent<EnemyChaser>();
        if (chaser == null || chaser.data == null)
        {
            Debug.LogError("ReturnEnemy: 敌人没有 EnemyChaser 或 data 为空，销毁了事");
            Destroy(enemy);
            return;
        }

        EnemyType type = chaser.data.enemyType;
        if (!pools.TryGetValue(type, out List<GameObject> list))
        {
            Debug.LogError("ReturnEnemy: 未知类型 " + type + "，销毁");
            Destroy(enemy);
            return;
        }

        if (list.Contains(enemy))
            return;

        enemy.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        enemy.SetActive(false);
        list.Add(enemy);
    }
}
