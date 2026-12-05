using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private float worldSpeed = 10f;
    [SerializeField] private float acceleration = 0.5f;
    [SerializeField] private float maxWorldSpeed = 25f;
    public float WorldSpeed => worldSpeed;
    public event Action OnLose;
    public event Action OnNewRecord;
    private bool isLose;
    public bool IsGameEnded => isLose;
    private float distance = 0f;
    public float Distance => distance;
    private int bestDistance;
    public int BestDistance => bestDistance;

    private void Awake()
    {
        bestDistance = PlayerPrefs.GetInt("BestDistance", 0);
    }

    private void Update()
    {
        if(!isLose)
        {
            worldSpeed = Math.Min(maxWorldSpeed, worldSpeed + acceleration * Time.deltaTime);
            distance += worldSpeed * Time.deltaTime;
        }
    }
    public void Lose()
    {
        if(isLose) return;
        if((int)distance > bestDistance)
        {
            OnNewRecord?.Invoke();
            bestDistance = (int)distance;
            PlayerPrefs.SetInt("BestDistance", (int)distance);
            PlayerPrefs.Save();
        }
        isLose = true;
        OnLose?.Invoke();
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    [ContextMenu("Reset Record")]
    private void ResetRecord()
    {
        bestDistance = 0;
        PlayerPrefs.DeleteKey("BestDistance");
        PlayerPrefs.Save();
    }
}
