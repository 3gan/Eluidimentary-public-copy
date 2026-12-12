using UnityEngine;
using System.Collections;

public class Interactable : MonoBehaviour
{
    public GameObject endScreen;
    private bool triggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (triggered)
            return;

        if (other.GetComponentInParent<PlayerMovement>() != null)
        {
            triggered = true;
            endScreen.SetActive(true);
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
