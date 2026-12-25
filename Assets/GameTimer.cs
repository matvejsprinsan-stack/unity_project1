using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (timeRemaining > 0) {
        timeRemaining = timeRemaining - Time.deltaTime;
        }
        timerText.text = "Время: " + Mathf.CeilToInt(timeRemaining);
    }
    public TMP_Text timerText;

    public float timeRemaining = 30f;
}
