using TMPro;
using UnityEngine;

public class ScoreUI : MonoBehaviour
{
	private TextMeshProUGUI _field;

	private int _score;

	private void Awake()
	{
		_field = GetComponent<TextMeshProUGUI>();
	}

	private void Start()
	{
		_field.text = _score.ToString();
	}

	public void IncreaseScore()
	{
		_score++;
		_field.text = _score.ToString();
	}
}
