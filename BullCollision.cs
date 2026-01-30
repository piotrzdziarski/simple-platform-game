using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BullCollision : MonoBehaviour
{
	AudioSource audioSource;
	MovingBull movingBull;
	PlayerController playerController;
    	CounterController counterController;
	public AudioClip clip;
	public GameObject particlesPrefab;

	void Start() {
		playerController = GameObject.Find("Girl").GetComponent<PlayerController>();
        	counterController = GameObject.Find("Manager").GetComponent<CounterController>();
        	audioSource = GetComponent<AudioSource>();
        	movingBull = GetComponent<MovingBull>();
    	}

	// The method may be overtriggered, so it's timeouted by the player script
	private void OnTriggerEnter2D(Collider2D collision) {
		if (movingBull.killed) return;
		if (!playerController.deathTimeouted && collision.gameObject.name == "Girl") {
            		if (collision.gameObject.transform.position.y > gameObject.transform.position.y + 0.7) {
                		AudioSource.PlayClipAtPoint(clip, gameObject.transform.position);
                		gameObject.GetComponent<Animator>().SetTrigger("dead");
                		movingBull.falling = true;
                		counterController.AddBullKill();
				GameObject particle = Instantiate(particlesPrefab, 
gameObject.transform.position + new Vector3(0, 0, 10), gameObject.transform.rotation);
				particle.GetComponent<Renderer>().sortingLayerName = "Player";
				Invoke("DestroyBull", 1.5f);
            		} else {
				playerController.deathTimeouted = true;
                		collision.gameObject.GetComponent<Animator>().SetTrigger("fail");
                		audioSource.Play();
            		}
        	}
	}

	void DestroyBull() {
		Destroy(this.gameObject);
	}
}
