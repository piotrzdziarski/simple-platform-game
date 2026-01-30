using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BearCollision : MonoBehaviour
{
	AudioSource audioSource;
	MovingBear movingBear;
	PlayerController playerController;
    	CounterController counterController;
	public AudioClip clip;
	public GameObject particlesPrefab;

	void Start() {
		playerController = GameObject.Find("Girl").GetComponent<PlayerController>();
        	counterController = GameObject.Find("Manager").GetComponent<CounterController>();
        	audioSource = GetComponent<AudioSource>();
        	movingBear = GetComponent<MovingBear>();
    	}

	// The method may be overtriggered, so it's timeouted by the player script
	private void OnTriggerEnter2D(Collider2D collision) {
		if (movingBear.killed) return;
		
		if (!playerController.deathTimeouted && collision.gameObject.name == "Girl") {
            		if (collision.gameObject.transform.position.y - 0.15f < gameObject.transform.position.y && (
(playerController.dirToRight && movingBear.isTurnedRight && collision.gameObject.transform.position.x < gameObject.transform.position.x)
|| (!playerController.dirToRight && !movingBear.isTurnedRight && collision.gameObject.transform.position.x > gameObject.transform.position.x))) {
                		AudioSource.PlayClipAtPoint(clip, gameObject.transform.position);
                		gameObject.GetComponent<Animator>().SetTrigger("dead");
				collision.gameObject.GetComponent<Animator>().SetTrigger("melee");
                		movingBear.falling = true;
                		counterController.AddBullKill();
				GameObject particle = Instantiate(particlesPrefab, 
gameObject.transform.position + new Vector3(0, 0, 10), gameObject.transform.rotation);
				particle.GetComponent<Renderer>().sortingLayerName = "Player";
				Invoke("DestroyBear", 1.5f);
            		} else {
				playerController.deathTimeouted = true;
                		collision.gameObject.GetComponent<Animator>().SetTrigger("fail");
                		audioSource.Play();
            		}
        	}
	}

	void DestroyBear() {
		Destroy(this.gameObject);
	}
}
