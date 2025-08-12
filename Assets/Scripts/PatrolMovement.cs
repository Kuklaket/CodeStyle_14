using UnityEngine;

public class PatrolMovement : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private Transform _waypointsParent;

    private int _waypointStep = 1;
    private Transform[] _waypoints;
    private int _currentWaypointIndex;

    private void Awake()
    {
        _waypoints = new Transform[_waypointsParent.childCount];

        for (int i = 0; i < _waypointsParent.childCount; i++)
            _waypoints[i] = _waypointsParent.GetChild(i);
    }

    private void Update()
    {
        Transform currentWaypoint = _waypoints[_currentWaypointIndex];
        transform.position = Vector3.MoveTowards(transform.position, currentWaypoint.position, _speed * Time.deltaTime);

        if (transform.position == currentWaypoint.position)
            SetNextWaypoint();
    }

    private void SetNextWaypoint()
    {
        _currentWaypointIndex = (_currentWaypointIndex + _waypointStep) % _waypoints.Length;
        Vector3 nextPosition = _waypoints[_currentWaypointIndex].position;
        Vector3 direction = nextPosition - transform.position;

        if (direction != Vector3.zero)
            transform.forward = direction.normalized;
    }
}