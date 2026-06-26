using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private float smoothSpeed = 8f;

    private Transform player;
    private float zOffset;
    private float targetX;
    private bool locked;

    public float TargetX => targetX;

    void Start()
    {
        player = GameObject.FindWithTag("Player")?.transform;
        zOffset = transform.position.z;
        targetX = transform.position.x;
    }

    void LateUpdate()
    {
        if (player == null || locked) return;

        float desiredX = player.position.x;
        float camHalfWidth = Camera.main.orthographicSize * Camera.main.aspect;
        if (desiredX < camHalfWidth) desiredX = camHalfWidth;

        targetX = Mathf.Lerp(targetX, desiredX, smoothSpeed * Time.deltaTime);

        Vector3 pos = transform.position;
        pos.x = targetX;
        pos.y = 0;
        pos.z = zOffset;
        transform.position = pos;
    }

    public void Lock()   { locked = true; }
    public void Unlock() { locked = false; }
}
