using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{

    public static GameManager Instance;

    public int artifact = 0;
    public int totalArtifact = 3;

    public TMP_Text artifactText;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        UpdateUI();
    }

    public void TambahArtifact()
    {
        artifact++;
        UpdateUI();
    }

    void UpdateUI()
    {
        artifactText.text = "Artifact : " + artifact + "/" + totalArtifact;
    }
}