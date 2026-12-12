using UnityEngine;
using System.Collections;

public class PopupText : MonoBehaviour
{
    public void Show()
    {
        gameObject.SetActive(true);
        StartCoroutine(Hide());
    }

    IEnumerator Hide()
    {
        yield return new WaitForSeconds(1);
        gameObject.SetActive(false);
    }
}