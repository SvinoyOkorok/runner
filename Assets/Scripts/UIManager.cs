using System;
using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private TMP_Text distanceText;
    [SerializeField] private GameObject losePanel;
    private void OnEnable()
    {
        gameManager.OnLose += ShowLosePanel;
    }

    private void OnDisable()
    {
        gameManager.OnLose -= ShowLosePanel;
    }

    private void Update()
    {
        distanceText.text = ((int)gameManager.Distance).ToString();
    }

    private void ShowLosePanel()
    {
        losePanel.SetActive(true);
    }
}
