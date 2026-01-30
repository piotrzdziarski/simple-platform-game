using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingCactus : MonoBehaviour
{
	float directionY = -0.5f;

	void Update() {
		gameObject.transform.position += new Vector3(0, directionY * Time.deltaTime);
		if (gameObject.transform.position.y < -2.4f)
			directionY = 0.5f;
		if (gameObject.transform.position.y > -1.6f)
			directionY = -0.5f;
	}
}
