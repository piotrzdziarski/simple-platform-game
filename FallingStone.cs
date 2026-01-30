using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FallingStone : MonoBehaviour
{
	AudioSource audioSource;
	PlayerController playerController;

	void Start() {
		audioSource = GetComponent<AudioSource>();
		playerController = GameObject.Find("Girl").GetComponent<PlayerController>();
	}

	void Update() {
		gameObject.transform.position -= new Vector3(0, 5f * Time.deltaTime);
		if (gameObject.transform.position.y < -12f)
			gameObject.transform.position += new Vector3(0, 12.222f);
	}

	private void OnTriggerEnter2D(Collider2D collision) {
		if (!playerController.deathTimeouted && collision.gameObject.name == "Girl") {
			playerController.deathTimeouted = true;
			collision.gameObject.GetComponent<Animator>().SetTrigger("fail");
			audioSource.Play();
		}
	}
}
