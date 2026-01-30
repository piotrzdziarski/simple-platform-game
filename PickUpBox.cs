using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickUpBox : MonoBehaviour
{
	public GameObject particlesPrefab;
	bool triggered = false;
	CounterController counterController;
	AudioSource audioSource;

	void Start() {
		counterController = GameObject.Find("Manager").GetComponent<CounterController>();
		if (counterController == null)
			Debug.LogError("CounterController doesn'tt exist");
		audioSource = GameObject.Find("Manager").GetComponent<AudioSource>();
	}
    
	private void OnTriggerEnter2D(Collider2D collision) {
        	if (!triggered && collision.gameObject.name == "Girl") {
			triggered = true;
           		Destroy(this.gameObject);
			audioSource.Play();
            		counterController.IncrementCounter();
			GameObject particle = Instantiate(particlesPrefab, 
transform.position + new Vector3(0, 0, -10), transform.rotation);
			particle.GetComponent<Renderer>().sortingLayerName = "FirstPlane";
        	}
	}
}