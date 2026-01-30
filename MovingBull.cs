using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingBull : MonoBehaviour
{
    	GameController gameController;
	float directionX = -4f;
	public bool falling = false;
	public float startPos;
	float endPos;
	public bool killed = false;

	void Start() {
		gameController = GameObject.Find("Manager").GetComponent<GameController>();
		endPos = startPos + 7;
	}

	void Update() {
		if (!gameController.isPlaying) return;
		if (falling) {
			if (!killed) {
				killed = true;
				Destroy(GetComponent<BoxCollider2D>());
			}
			return;
       		}
		gameObject.transform.position += new Vector3(directionX * Time.deltaTime, 0);
		if (gameObject.transform.position.x > endPos) {
            		directionX = -4f;
            		gameObject.transform.rotation = new Quaternion(0, 180, 0, 0);
        	}
		if (gameObject.transform.position.x < startPos) {
            		directionX = 4f;
            		gameObject.transform.rotation = new Quaternion(0, 0, 0, 0);
        	}		
	}
}
