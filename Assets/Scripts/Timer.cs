using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    Text timerText; 
    float elapsedTime;

    public float tiempo;
    
    void Start()
    {
        timerText = GetComponent<Text>();
    }

    void Update()
    {
        tiempo += Time.deltaTime;
        int time = (int)tiempo;
        timerText.text = time.ToString();
    }
    
    
}
