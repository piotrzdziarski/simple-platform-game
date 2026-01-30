using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
	GameController gameController;
	Animator anim;
	Rigidbody2D rgdBody;
	CircleCollider2D circleCollider;
	public bool dirToRight = true;
	public bool onTheGround = true;
	private float radius = .2f;
	public bool deathTimeouted = false;
	public Transform groundTester;
	public LayerMask layersToTest;
	public float heroSpeed;
	public float jumpForce;
	public Transform startPoint;
	AudioSource audioSource;
	AudioSource damageSoundHolder;
	bool fallTimeouted = false;
	
	// Start is called before the first frame update
	void Start()
	{
		gameController = GameObject.Find("Manager").GetComponent<GameController>();
		anim = GetComponent<Animator>();
		rgdBody = GetComponent<Rigidbody2D>();
		circleCollider = GetComponent<CircleCollider2D>();
		audioSource = GetComponent<AudioSource>();
		damageSoundHolder = GameObject.Find("DamageSoundHolder").GetComponent<AudioSource>();
	}

	// Update is called once per frame
	void Update()
	{
		if (!gameController.isPlaying) return;
		if (anim.GetCurrentAnimatorStateInfo(0).IsName("cactusContact")) {
			rgdBody.velocity = Vector2.zero;
			circleCollider.offset = new Vector2(0, 0);
			return;
		}
		if (!fallTimeouted && groundTester.position.y < -2.5) {
			fallTimeouted = true;
			damageSoundHolder.Play();
			anim.SetTrigger("fail");			
		}
		onTheGround = Physics2D.OverlapCircle(groundTester.position, radius, layersToTest);
		float horizontalMove = Input.GetAxis("Horizontal");
		rgdBody.velocity = new Vector2(horizontalMove * heroSpeed, rgdBody.velocity.y);
		if (horizontalMove < 0 && dirToRight) Flip();
		if (horizontalMove > 0 && !dirToRight) Flip();
		anim.SetFloat("speed", Mathf.Abs(horizontalMove));
		if (Input.GetKeyDown(KeyCode.Space) && onTheGround && !deathTimeouted) {
			rgdBody.AddForce(new Vector2(0f, jumpForce));
			anim.SetTrigger("jump");
			audioSource.Play();
		}
	}

	void Flip() {
		dirToRight = !dirToRight;
		Vector3 heroScale = gameObject.transform.localScale;
		heroScale.x *= -1;
		gameObject.transform.localScale = heroScale;
	}

	public void restartHero() {
		circleCollider.offset = new Vector2(0, -0.9f);
		gameObject.transform.position = startPoint.position;
		fallTimeouted = false;
		deathTimeouted = false;
	}
}
