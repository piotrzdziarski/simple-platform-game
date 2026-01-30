using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CactusCollision : MonoBehaviour
{
	PlayerController playerController;
	AudioSource audioSource;

	void Start() {
		playerController = GameObject.Find("Girl").GetComponent<PlayerController>();
		audioSource = GetComponent<AudioSource>();
	}

	// The method may be overtriggered, so it's timeouted by the player script
	private void OnTriggerEnter2D(Collider2D collision) {
playerController = GameObject.Find("Girl").GetComponent<PlayerController>();
		if (!playerController.deathTimeouted && collision.gameObject.name == "Girl") {
			playerController.deathTimeouted = true;
			collision.gameObject.GetComponent<Animator>().SetTrigger("fail");
			audioSource.Play();
		}
	}
}
