using UnityEngine;

public class PlatformSpawner : MonoBehaviour
{
	[SerializeField]
	private Transform[] _spawnPoints;

	[SerializeField]
	private GameObject _platformPrefab;

	[SerializeField]
	private float _verticalOffset = 0.7f;

	private float? _lastPointPositionY;

	private void Start()
	{
		Spawn();
	}

	public void Spawn()
	{
		Transform transform = _spawnPoints[Random.Range(0, _spawnPoints.Length)];
		float num = ((!_lastPointPositionY.HasValue) ? transform.position.y : (_lastPointPositionY.Value + _verticalOffset));
		transform.position = new Vector3(transform.position.x, num, transform.position.z);
		_lastPointPositionY = num;
		Object.Instantiate(_platformPrefab, transform.position, Quaternion.identity);
	}
}
