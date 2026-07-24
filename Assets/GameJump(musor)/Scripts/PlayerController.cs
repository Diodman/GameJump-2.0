using UnityEngine;
using UnityEngine.Events;

public class PlayerController : MonoBehaviour
{
	public UnityEvent Landed;

	public UnityEvent Dead;

	[SerializeField]
	private float _jumpForce;

	[SerializeField]
	private ContactFilter2D _platform;

	private Rigidbody2D _rigidbody;

	private AudioSource audioSource;

	private bool _isOnPlatform => _rigidbody.IsTouching(_platform);

	private void Start()
	{
		audioSource = GetComponent<AudioSource>();
	}

	private void Awake()
	{
		_rigidbody = GetComponent<Rigidbody2D>();
	}

	public void Jump()
	{
		if (_isOnPlatform)
		{
			_rigidbody.AddForce(Vector2.up * _jumpForce, ForceMode2D.Impulse);
			audioSource.Play();
		}
	}

	private void OnCollisionEnter2D(Collision2D collision)
	{
		GameObject gameObject = collision.gameObject;
		if (gameObject.transform.parent != null && gameObject.transform.parent.TryGetComponent<Platform>(out var component))
		{
			component.StopMovement();
		}
		if (gameObject.CompareTag("PlatformWall"))
		{
			Dead?.Invoke();
		}
		else if (gameObject.CompareTag("Platform"))
		{
			gameObject.tag = "Untagged";
			Landed?.Invoke();
		}
	}
}
