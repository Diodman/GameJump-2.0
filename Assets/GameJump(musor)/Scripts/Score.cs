using UnityEngine;

public class Score : MonoBehaviour
{
	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.CompareTag("Player"))
		{
			ScoreManeger.score += 1f;
			Object.Destroy(base.gameObject);
		}
	}
}
