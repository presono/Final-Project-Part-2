using System.Collections;
using UnityEngine;

public class AutoDisableUI : MonoBehaviour
{
    [SerializeField] private float displayDuration = 1.2f;

    // start hide timer when object is activated
    private void OnEnable()
    {
        StopAllCoroutines();
        StartCoroutine(DisableAfterDelay());
    }

    // deactivate ui element
    private IEnumerator DisableAfterDelay()
    {
        yield return new WaitForSeconds(displayDuration);
        gameObject.SetActive(false);
    }
}