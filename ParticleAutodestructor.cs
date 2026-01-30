using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class ParticleAutodestructor : MonoBehaviour {
	void Start () {
		Invoke("Autodestructor", 5f);// method, time to call method.
	}

	void Autodestructor()
	{
 		Destroy(this.gameObject);
 	}
}