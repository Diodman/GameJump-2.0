using UnityEngine;
using UnityEngine.UI;

public class ScoreManeger : MonoBehaviour
{
	[SerializeField]
	private Text HighscoreText;

	[SerializeField]
	private Text ScoreText;

	public static float score;

	private int highscore;

	private void Start()
	{
		score = 0f;
	}

	private void Update()
	{
		highscore = (int)score;
		ScoreText.text = "Score: " + highscore;
		if (PlayerPrefs.GetInt("score") <= highscore)
		{
			PlayerPrefs.SetInt("score", highscore);
		}
		HighscoreText.text = "Highscore: " + PlayerPrefs.GetInt("score");
	}
}
