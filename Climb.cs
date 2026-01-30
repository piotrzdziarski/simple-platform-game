using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Climb : MonoBehaviour
{
	PlayerController playerController;
	Rigidbody2D playerRigidBody;

	void Start() {
		GameObject girl = GameObject.Find("Girl");
		playerController = girl.GetComponent<PlayerController>();
		playerRigidBody = girl.GetComponent<Rigidbody2D>();
	}

	private void OnTriggerStay2D(Collider2D collision) {
		if (collision.gameObject.name == "Girl") {
			playerRigidBody.gravityScale = 0;
			collision.gameObject.transform.position += new Vector3(0, 1f * Time.deltaTime);
		}
	}

	private void OnTriggerExit2D(Collider2D collision) {
		if (collision.gameObject.name == "Girl")
			playerRigidBody.gravityScale = 1;
	}
}
