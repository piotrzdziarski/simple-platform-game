using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameController : MonoBehaviour
{
	public bool isPlaying;
	bool newGame;
	public bool gameRestarted = false;
	int gameRestartedFrameCount = 0;
	public GameObject menu;
	GameObject menuTopLeft; GameObject menuTopCenter; GameObject menuTopRight;
	GameObject menuMiddleLeft; GameObject menuMiddleCenter; GameObject menuMiddleRight;
	GameObject menuBottomLeft; GameObject menuBottomCenter; GameObject menuBottomRight;
	GameObject manager;
	ButtonImageHolder buttonImageHolder;
	public GameObject buttonNewOrResume;
	public TextMeshProUGUI buttonNewOrResumeText;
	public GameObject buttonNew;
	GameObject buttonQuit;
	public GameObject victory;
	public GameObject score;
	public GameObject scoredBoxes;
	TimerController timerController;
	CounterController counterController;
	AudioSource eventSystemAudioSource;

	void Start() {
		Time.timeScale = 0f;
		Scene desert = SceneManager.GetSceneByName("Desert");
		if (!desert.isLoaded)
			SceneManager.LoadScene("Desert", LoadSceneMode.Additive);
		menu = GameObject.Find("Menu");
		menuTopLeft = GameObject.Find("Menu_Top_Left");
		menuTopCenter = GameObject.Find("Menu_Top_Center");
		menuTopRight = GameObject.Find("Menu_Top_Right");
		menuMiddleLeft = GameObject.Find("Menu_Middle_Left");
		menuMiddleCenter = GameObject.Find("Menu_Middle_Center");
		menuMiddleRight = GameObject.Find("Menu_Middle_Right");
		menuBottomLeft = GameObject.Find("Menu_Bottom_Left");
		menuBottomCenter = GameObject.Find("Menu_Bottom_Center");
		menuBottomRight = GameObject.Find("Menu_Bottom_Right");
		manager = GameObject.Find("Manager");
		buttonImageHolder = manager.GetComponent<ButtonImageHolder>();
		buttonNewOrResume = GameObject.Find("Button_New_or_Resume");
		buttonNew = GameObject.Find("Button_New");
		buttonNew.SetActive(false);
		buttonQuit = GameObject.Find("Button_Quit");
		victory = GameObject.Find("Victory");
		victory.SetActive(false);
		score = GameObject.Find("Score");
		score.SetActive(false);
		scoredBoxes = GameObject.Find("Scored_boxes");
		scoredBoxes.SetActive(false);
		timerController = manager.GetComponent<TimerController>();
		counterController = manager.GetComponent<CounterController>();
		eventSystemAudioSource = GameObject.Find("EventSystem").GetComponent<AudioSource>();
	}

	void Update() {
		if (gameRestarted) {
			if (gameRestartedFrameCount == 2) {
				gameRestarted = false;
				Play();
			}
			gameRestartedFrameCount++;
		}
		if (Input.GetKeyDown(KeyCode.Escape)) {
			if (isPlaying) {
				isPlaying = false;
				menu.SetActive(true);
				Time.timeScale = 0f;
				eventSystemAudioSource.Pause();
			} else Play();
		}
	}

	void Play() {
		isPlaying = true;
		menu.SetActive(false);
		Time.timeScale = 1f;
		eventSystemAudioSource.Play();
	}

	public void NewOrResume() {
		if (!newGame) {
			newGame = true;
			buttonNew.SetActive(true);
			buttonNewOrResumeText.text = "Resume";
			eventSystemAudioSource.Stop();
		}
		Play();
	}

	public void New() {
		Scene scene = SceneManager.GetSceneByName("Desert");
		if (scene.isLoaded) SceneManager.UnloadSceneAsync("Desert");
		scene = SceneManager.GetSceneByName("Jungle");
		if (scene.isLoaded) SceneManager.UnloadSceneAsync("Jungle");
		SceneManager.LoadScene("Desert", LoadSceneMode.Additive);
		timerController.reset();
		counterController.ResetCounter();
		Color white = new Color(1,1,1,1);
		menuTopLeft.GetComponent<Image>().color = white;
		menuTopCenter.GetComponent<Image>().color = white;
		menuTopRight.GetComponent<Image>().color = white;
		menuMiddleLeft.GetComponent<Image>().color = white;
		menuMiddleCenter.GetComponent<Image>().color = white;
		menuMiddleRight.GetComponent<Image>().color = white;
		menuBottomLeft.GetComponent<Image>().color = white;
		menuBottomCenter.GetComponent<Image>().color = white;
		menuBottomRight.GetComponent<Image>().color = white;
		buttonNewOrResume.SetActive(true);
		buttonNewOrResume.GetComponent<Image>().sprite = buttonImageHolder.desertImage;
		buttonNew.GetComponent<Image>().sprite = buttonImageHolder.desertImage;
		buttonQuit.GetComponent<Image>().sprite = buttonImageHolder.desertImage;
		victory.SetActive(false);
		score.SetActive(false);
		scoredBoxes.SetActive(false);
		eventSystemAudioSource.Stop();
		gameRestarted = true;
		gameRestartedFrameCount = 0;
	}

	public void Quit() {
		Application.Quit();
	}
}