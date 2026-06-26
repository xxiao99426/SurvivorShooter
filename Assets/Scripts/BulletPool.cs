using UnityEngine;
using System.Collections.Generic;

public class BulletPool : MonoBehaviour
{
    [SerializeField]private GameObject bulletPrefab;
    [SerializeField] private int poolSize  = 20;
    private  List<GameObject> pool;

    private void Awake()
    {
        pool = new List<GameObject>();
        for(int i = 0; i < poolSize; i++)
        {
            GameObject bullet =  Instantiate(bulletPrefab);
            bullet.SetActive(false);
            pool.Add(bullet);
        }
    }

    public GameObject GetBullet()
    {
        if (pool.Count > 0)
        {
            GameObject bullet = pool[pool.Count - 1];
            bullet.GetComponent<Bullet>().pool = this;
            pool.RemoveAt(pool.Count - 1);
            return bullet;
        }
        else
        {
            GameObject bullet = Instantiate(bulletPrefab);
            bullet.GetComponent<Bullet>().pool = this;
            return bullet;
        }
    }

    public void ReturnBullet(GameObject bullet)
    {
        if (pool.Contains(bullet))
            return;
        bullet.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        bullet.SetActive(false);
        pool.Add(bullet);
    }
}
