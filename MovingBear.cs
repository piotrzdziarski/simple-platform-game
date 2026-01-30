using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingBear : MonoBehaviour
{
    	GameController gameController;
	BoxCollider2D boxCollider2D;
	CapsuleCollider2D capsuleCollider2D;
	SpriteRenderer spriteRenderer;
	float directionX = -2f;
	public bool isTurnedRight = false;
	public bool falling = false;
	public float startPos;
	float endPos;
	public bool killed = false;

	void Start() {
		gameController = GameObject.Find("Manager").GetComponent<GameController>();
		boxCollider2D = GetComponent<BoxCollider2D>();
		capsuleCollider2D = GetComponent<CapsuleCollider2D>();
		spriteRenderer = GetComponent<SpriteRenderer>();
		endPos = startPos + 7;
	}

	void Update() {
		if (!gameController.isPlaying) return;
		if (falling) {
			if (!killed) {
				killed = true;
				Destroy(GetComponent<BoxCollider2D>());
			}
			return;
       		}
		gameObject.transform.position += new Vector3(directionX * Time.deltaTime, 0);
		if (gameObject.transform.position.x > endPos) {
			isTurnedRight = false;
            		directionX = -2f;
            		gameObject.transform.rotation = new Quaternion(0, 180, 0, 0);
        	}
		if (gameObject.transform.position.x < startPos) {
			isTurnedRight = true;
            		directionX = 2f;
            		gameObject.transform.rotation = new Quaternion(0, 0, 0, 0);
        	}
		if (spriteRenderer.sprite.name[0] == 'A') {
			if (spriteRenderer.sprite.name[8] == '3' || spriteRenderer.sprite.name[8] == '4' || spriteRenderer.sprite.name[8] == '5' || spriteRenderer.sprite.name[8] == '6' || spriteRenderer.sprite.name[8] == '7')
				boxCollider2D.offset = new Vector2(0, 1);
			else if (spriteRenderer.sprite.name[8] == '1' || spriteRenderer.sprite.name[8] == '2')
				boxCollider2D.offset = new Vector2(0, -1);
			else boxCollider2D.offset = new Vector2(0, -0.4f);

			capsuleCollider2D.offset = new Vector2(0.5f, 0.5f);
			capsuleCollider2D.size = new Vector2(7.5f, 7.5f);
		} else {
			boxCollider2D.offset = new Vector2(0, -0.4f);
			capsuleCollider2D.offset = new Vector2(0, 0);
			capsuleCollider2D.size = new Vector2(7f, 7f);
		}	
	}
}
