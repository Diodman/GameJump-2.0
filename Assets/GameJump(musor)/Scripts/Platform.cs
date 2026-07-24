using UnityEngine;

public class Platform : MonoBehaviour
{
	[SerializeField]
	private float _moveSpeed;

	private GameObject _player;

	private int _moveDirection;

	private bool _hasToMove = true;

	private void Awake()
	{
		_player = GameObject.FindGameObjectWithTag("Player");
		_moveDirection = ((base.transform.position.x < _player.transform.position.x) ? 1 : (-1));
	}

	private void Update()
	{
		if (_hasToMove)
		{
			base.transform.position += Vector3.right * _moveDirection * _moveSpeed * Time.deltaTime;
		}
	}

	public void StopMovement()
	{
		_hasToMove = false;
	}

	private void OnBecameInvisible()
	{
		Object.Destroy(base.gameObject);
	}
}
