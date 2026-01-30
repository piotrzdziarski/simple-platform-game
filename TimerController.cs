using UnityEngine;
using TMPro;

public class TimerController : MonoBehaviour {
	GameController gameController;
	public TextMeshProUGUI timerText;
	private float elapsedTime;

	void Start() {
		timerText.text = $"00:00";
		gameController = GameObject.Find("Manager").GetComponent<GameController>();
	}

    	void Update() {
        	if (!gameController.isPlaying) return;

        	elapsedTime += Time.deltaTime;
        	int minutes = Mathf.FloorToInt(elapsedTime / 60);
        	int seconds = Mathf.FloorToInt(elapsedTime % 60);

        	timerText.text = $"{minutes:00}:{seconds:00}";
    	}

	
	public void reset() {
		elapsedTime = 0;
	}
}
