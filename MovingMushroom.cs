using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingMushroom : MonoBehaviour
{
    float directionY = -0.5f;
    public float topY = -1.7f;

    void Update()
    {
        gameObject.transform.position += new Vector3(0, directionY * Time.deltaTime);
        if (gameObject.transform.position.y < topY - 0.8f)
            directionY = 0.5f;
        if (gameObject.transform.position.y > topY)
            directionY = -0.5f;
    }
}
