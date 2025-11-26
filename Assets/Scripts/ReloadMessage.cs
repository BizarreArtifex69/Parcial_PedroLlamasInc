using System.Collections;
using TMPro;
using UnityEngine;

public class ReloadMessage : MonoBehaviour
{
    public TMP_Text reloadText;
    public float blinkSpeed = 1.5f;

    private void Awake()
    {
        reloadText.enabled = false;
    }

    public void Show()
    {
        StopAllCoroutines();
        StartCoroutine(BlinkRoutine());
    }

    public void Hide()
    {
        StopAllCoroutines();
        reloadText.enabled = false;
    }

    private IEnumerator BlinkRoutine()
    {
        reloadText.enabled = true;

        while (true)
        {
            float alpha = (Mathf.Sin(Time.time * blinkSpeed) + 1f) / 2f;
            reloadText.alpha = Mathf.Lerp(0.3f, 1f, alpha);
            yield return null;
        }
    }
}
