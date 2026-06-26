using UnityEngine;
using System.Collections;

public class DamagePopUp : MonoBehaviour
{
    public void Show(int damage)
    {
        GetComponent<UnityEngine.UI.Text>().text = "-" + damage;
        StartCoroutine(FloatUp());
    }

    IEnumerator FloatUp()
    {
        float timer = 0f;
        float duration = 0.6f;
        Vector3 startPos = transform.position;
        Color c = GetComponent<UnityEngine.UI.Text>().color;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            transform.position = startPos + Vector3.up * timer * 40f;  // ÍùÉÏÆ®
            c.a = 1f - timer / duration;                                // ÂýÂýÍ¸Ã÷
            GetComponent<UnityEngine.UI.Text>().color = c;
            yield return null;
        }
        Destroy(gameObject);
    }
}
