using UnityEngine;
using System.Collections;

public class CameraShake : MonoBehaviour
{
    private CameraFollow camFollow;
    public bool IsShaking { get; private set; }

    void Start()
    {
        camFollow = GetComponent<CameraFollow>();
    }

    public void Shake(float strength, float time)
    {
        if (!GameSettings.VibrationOn) return;
        StopAllCoroutines();
        StartCoroutine(ShakeRoutine(strength, time));
    }

    IEnumerator ShakeRoutine(float strength, float time)
    {
        IsShaking = true;
        float timer = 0f;
        float baseX = camFollow != null ? camFollow.TargetX : transform.position.x;
        Vector3 basePos = transform.position;
        basePos.x = baseX;

        while (timer < time)
        {
            Vector2 offset = Random.insideUnitCircle * strength;
            transform.position = basePos + (Vector3)offset;
            timer += Time.unscaledDeltaTime;
            yield return null;
        }

        IsShaking = false;
    }
}
