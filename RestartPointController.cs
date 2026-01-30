using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RestartPointController : MonoBehaviour
{
    public PlayerController playerController;

    // Use this for initialization
    void Start()
    {
    }
    // Update is called once per frame
    public void UpdateStartPoint(Transform newTransform)
    {
        playerController.startPoint = newTransform;
    }
}