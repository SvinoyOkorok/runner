using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private float worldSpeed = 10f;
    public float WorldSpeed => worldSpeed;
    public event Action OnLose;
    private bool isLose;
    public bool IsGameEnded => isLose;
    private float distance = 0f;
    public float Distance => distance;

    private void Update()
    {
        if(!isLose)
        {
            distance += worldSpeed * Time.deltaTime;
        }
    }
    public void Lose()
    {
        if(isLose) return;
        isLose = true;
        OnLose?.Invoke();
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
