using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Finish : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
{
    Debug.Log("MENYENTUH FINISH");

    if (collision.CompareTag("Player"))
    {
        Debug.Log("PLAYER MASUK");

        if (GameManager.Instance.artifact >= GameManager.Instance.totalArtifact)
        {
            Debug.Log("YOU WIN");
            SceneManager.LoadScene("WinScene");
        }
    }
}
}