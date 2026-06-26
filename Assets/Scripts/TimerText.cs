using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class TimerText : MonoBehaviour
{
    public float timeLeft = 60f;
    public TMP_Text timerText;
void Update()
{
    timeLeft -= Time.deltaTime;

    if (timeLeft <= 0)
    {
        timeLeft = 0;
        timerText.text = "Time : 0";

        SceneManager.LoadScene("Tampilanutama");
        return;
    }

    timerText.text = "Time : " + Mathf.Ceil(timeLeft);

}
}