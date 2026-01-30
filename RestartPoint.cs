using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RestartPoint : MonoBehaviour
{
	bool triggered = false;
	public GameObject restartPointManager;
	RestartPointController restartPointController;
	SpriteRenderer spriteRenderer;
	AudioSource audioSource;

	void Start() {
		spriteRenderer = GetComponent<SpriteRenderer>();
		audioSource = GetComponent<AudioSource>();
		restartPointController = restartPointManager.GetComponent<RestartPointController>();
	}

	void OnTriggerEnter2D(Collider2D other) {
		if (!triggered && other.gameObject.tag == "Player") {
			triggered = true;
			restartPointController.UpdateStartPoint(this.gameObject.transform);
			spriteRenderer.color = new Color(0.3f, 0.7f, 0.2f);
			audioSource.Play();
		}
    }
}