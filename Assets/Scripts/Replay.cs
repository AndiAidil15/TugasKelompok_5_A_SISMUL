using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Replay : MonoBehaviour
{
     public void PlayAgain()
    {
        SceneManager.LoadScene("Tampilanutama");
    }

    public void Tampilanutama()
    {
        SceneManager.LoadScene("Tampilanutama");
    }
}