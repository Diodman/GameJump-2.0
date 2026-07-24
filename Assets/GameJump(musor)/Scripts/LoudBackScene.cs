using UnityEngine;
using UnityEngine.SceneManagement;

public class LoudBackScene : MonoBehaviour
{
	public void ButtonPlay()
	{
		SceneManager.LoadScene(1);
	}

	public void ButtonBack()
	{
		SceneManager.LoadScene(0);
	}
}
