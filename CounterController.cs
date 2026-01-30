using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CounterController : MonoBehaviour
{
    int boxPoints;
    public TextMeshProUGUI counterView;
    // Use this for initialization
    void Start()
    {
        ResetCounter();
    }
    public void IncrementCounter()
    {
        //boxPoints++;
        boxPoints += 10;
        counterView.text = boxPoints.ToString();
    }
    public void AddBullKill()
    {
        boxPoints += 20;
        counterView.text = boxPoints.ToString();
    }

    public void ResetCounter()
    {
        boxPoints = 0;
        counterView.text = boxPoints.ToString();
    }
    
    public int getPoints() { return boxPoints; }
}