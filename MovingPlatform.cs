using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    GameController gameController;
    public Transform navStartPoint;
    public Transform navEndPoint;
    public float speed;
    private Vector2 startPoint;
    private Vector2 endPoint;
    private Vector2 currentPlatformPosition;
    float pauseTime;

    // Use this for initialization
    void Start()
    {
	gameController = GameObject.Find("Manager").GetComponent<GameController>();
        startPoint = navStartPoint.position;
        endPoint = navEndPoint.position;
        Destroy(navStartPoint.gameObject);
        Destroy(navEndPoint.gameObject);
    }
    // Update is called once per frame
    void Update()
    {
	if (!gameController.isPlaying) return;
        currentPlatformPosition = Vector2.Lerp(startPoint, endPoint, Mathf.PingPong(Time.time * speed, 1));
        transform.position = currentPlatformPosition;
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!gameController.gameRestarted && other.gameObject.tag == "Player")
        {
         	other.transform.parent = transform;
        	other.attachedRigidbody.Sleep();
        }
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if (!gameController.gameRestarted && other.gameObject.tag == "Player")
            other.transform.parent = null;
    }
}