using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelComplete : MonoBehaviour
{
	GameObject menuTopLeft; GameObject menuTopCenter; GameObject menuTopRight;
	GameObject menuMiddleLeft; GameObject menuMiddleCenter; GameObject menuMiddleRight;
	GameObject menuBottomLeft; GameObject menuBottomCenter; GameObject menuBottomRight;
	ButtonImageHolder buttonImageHolder;
	GameObject buttonNewOrResume;
	GameObject buttonQuit;
	GameController gameController;
	bool triggered = false;
	SpriteRenderer spriteRenderer;
	AudioSource audioSource;

	void Start() {
		spriteRenderer = GetComponent<SpriteRenderer>();
		audioSource = GetComponent<AudioSource>();
		menuTopLeft = GameObject.Find("Menu_Top_Left");
		menuTopCenter = GameObject.Find("Menu_Top_Center");
		menuTopRight = GameObject.Find("Menu_Top_Right");
		menuMiddleLeft = GameObject.Find("Menu_Middle_Left");
		menuMiddleCenter = GameObject.Find("Menu_Middle_Center");
		menuMiddleRight = GameObject.Find("Menu_Middle_Right");
		menuBottomLeft = GameObject.Find("Menu_Bottom_Left");
		menuBottomCenter = GameObject.Find("Menu_Bottom_Center");
		menuBottomRight = GameObject.Find("Menu_Bottom_Right");
		buttonImageHolder = GameObject.Find("Manager").GetComponent<ButtonImageHolder>();
		buttonNewOrResume = GameObject.Find("Button_New_or_Resume");
		buttonQuit = GameObject.Find("Button_Quit");
		gameController = GameObject.Find("Manager").GetComponent<GameController>();
	}

	void OnTriggerEnter2D(Collider2D other) {
		if (!triggered && other.gameObject.tag == "Player") {
			triggered = true;
			spriteRenderer.color = new Color(0.3f, 0.9f, 0.3f);
			audioSource.Play();
			Invoke("LoadNewLevel", 1f);
		}
	}
	
	void LoadNewLevel() {
		SceneManager.UnloadSceneAsync("Desert");
		SceneManager.LoadScene("Jungle", LoadSceneMode.Additive);
		Color c = new Color(0,1,0,1);
		menuTopLeft.GetComponent<Image>().color = c;
		menuTopCenter.GetComponent<Image>().color = c;
		menuTopRight.GetComponent<Image>().color = c;
		menuMiddleLeft.GetComponent<Image>().color = c;
		menuMiddleCenter.GetComponent<Image>().color = c;
		menuMiddleRight.GetComponent<Image>().color = c;
		menuBottomLeft.GetComponent<Image>().color = c;
		menuBottomCenter.GetComponent<Image>().color = c;
		menuBottomRight.GetComponent<Image>().color = c;
		buttonNewOrResume.GetComponent<Image>().sprite = buttonImageHolder.jungleImage;
		gameController.buttonNew.GetComponent<Image>().sprite = buttonImageHolder.jungleImage;
		buttonQuit.GetComponent<Image>().sprite = buttonImageHolder.jungleImage;
	}
}
