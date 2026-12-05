using System;
using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private TMP_Text distanceText;
    [SerializeField] private GameObject losePanel;
    [SerializeField] private TMP_Text recordText;
    [SerializeField] private TMP_Text newRecordText;

    private void OnEnable()
    {
        gameManager.OnLose += ShowLosePanel;
        gameManager.OnNewRecord += ShowNewRecordText;
    }

    private void OnDisable()
    {
        gameManager.OnLose -= ShowLosePanel;
        gameManager.OnNewRecord -= ShowNewRecordText;
    }

    private void Update()
    {
        distanceText.text = "Distance: " + ((int)gameManager.Distance).ToString();
    }

    private void ShowLosePanel()
    {
        losePanel.SetActive(true);
        recordText.text = "Record: " + gameManager.BestDistance.ToString();
    }

    private void ShowNewRecordText()
    {
        newRecordText.text = "New Record!!!";
    }
}
