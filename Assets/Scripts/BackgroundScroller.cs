using UnityEngine;

/// <summary>
/// 街道用多块拼接，Boss战切到单张大图。
/// </summary>
public class BackgroundScroller : MonoBehaviour
{
    [SerializeField] private Sprite streetSprite;
    [SerializeField] private Sprite bossArenaSprite;
    [SerializeField] private Transform[] tiles;
    [SerializeField] private Transform bossBg; // Boss广场单张背景（放 Scene 里）

    private float tileWidth;

    void Start()
    {
        if (bossBg != null) bossBg.gameObject.SetActive(false);

        if (tiles == null || tiles.Length == 0) return;
        SpriteRenderer sr = tiles[0].GetComponent<SpriteRenderer>();
        tileWidth = (sr != null && sr.sprite != null) ? sr.sprite.bounds.size.x * tiles[0].localScale.x : 18f;

        for (int i = 0; i < tiles.Length; i++)
            tiles[i].position = new Vector3(i * tileWidth, 0, 0);
    }

    void LateUpdate()
    {
        if (tiles == null || tiles.Length == 0) return;
        Camera cam = Camera.main;
        if (cam == null) return;
        float camLeft = cam.transform.position.x - cam.orthographicSize * cam.aspect - 2f;

        for (int i = 0; i < tiles.Length; i++)
        {
            if (tiles[i].position.x + tileWidth < camLeft)
            {
                float maxX = float.MinValue;
                foreach (var t in tiles) if (t.position.x > maxX) maxX = t.position.x;
                tiles[i].position = new Vector3(maxX + tileWidth, 0, 0);
            }
        }
    }

    public void EnterBossArena(float camX)
    {
        foreach (var t in tiles) t.gameObject.SetActive(false);
        if (bossBg != null)
        {
            bossBg.position = new Vector3(camX, 0, 0);
            bossBg.GetComponent<SpriteRenderer>().sprite = bossArenaSprite;
            bossBg.gameObject.SetActive(true);
        }
    }

    public void ExitBossArena()
    {
        if (bossBg != null) bossBg.gameObject.SetActive(false);
        foreach (var t in tiles) t.gameObject.SetActive(true);
    }
}
