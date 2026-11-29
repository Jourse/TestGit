using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndPoint : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // ±º‰‘›Õ£
            Time.timeScale = 0;

            WinPanel.Instance.ShowMe();

        }
    }
}
