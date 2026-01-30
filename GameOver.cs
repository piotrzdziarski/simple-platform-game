using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameOver : MonoBehaviour
{
	bool triggered = false;
	SpriteRenderer spriteRenderer;
	AudioSource audioSource;
	AudioSource eventSystemAudioSource;
	GameController gameController;
	TimerController timerController;
	CounterController counterController;

	void Start() {
		spriteRenderer = GetComponent<SpriteRenderer>();
		audioSource = GetComponent<AudioSource>();
		eventSystemAudioSource = GameObject.Find("EventSystem").GetComponent<AudioSource>();
		GameObject manager = GameObject.Find("Manager");
		gameController = manager.GetComponent<GameController>();
		counterController = manager.GetComponent<CounterController>();
		timerController = manager.GetComponent<TimerController>();
	}

	void OnTriggerEnter2D(Collider2D other) {
		if (!triggered && other.gameObject.tag == "Player") {
			triggered = true;
			spriteRenderer.color = new Color(0.3f, 0.9f, 0.3f);
			audioSource.Play();
			Invoke("showGameOverScreen", 1f);
		}
	}
	
	void showGameOverScreen() {
		Time.timeScale = 0f;
		eventSystemAudioSource.Pause();
		gameController.buttonNewOrResume.SetActive(false);
		gameController.victory.SetActive(true);
		gameController.score.GetComponent<TextMeshProUGUI>().text = counterController.getPoints().ToString() + "/200";
		gameController.score.SetActive(true);
		gameController.scoredBoxes.SetActive(true);
		gameController.menu.SetActive(true);
	}
}
