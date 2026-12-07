using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float SpeedMultiplier { get; set; } = 1f;

    private Transform[] _path;
    private int _waypointIndex;
    private float _baseSpeed;
    private bool _isActive;

    private Enemy _enemy;

    private void Awake()
    {
        _enemy = GetComponent<Enemy>();
    }

    public void Initialize(Transform[] path, float moveSpeed)
    {
        _path = path;
        _baseSpeed = moveSpeed;
        _waypointIndex = 0;
        _isActive = true;
        SpeedMultiplier = 1f;

        if (_path != null && _path.Length > 0)
        {
            transform.position = _path[0].position;
        }
    }

    private void Update()
    {
        if (!_isActive || _path == null || _waypointIndex >= _path.Length) return;

        float currentSpeed = _baseSpeed * SpeedMultiplier;
        Transform target = _path[_waypointIndex];

        transform.position = Vector3.MoveTowards(transform.position, target.position, currentSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target.position) < 0.05f)
        {
            _waypointIndex++;

            if (_waypointIndex >= _path.Length)
            {
                _isActive = false;
                _enemy.ReachCore();
            }
        }
    }
}