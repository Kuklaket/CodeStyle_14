using UnityEngine;

public class PatrolMovement : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private Transform _waypointsParent;

    private Transform[] _waypoints;
    private int _currentWaypointIndex;

    private void Awake()
    {
        _waypoints = new Transform[_waypointsParent.childCount];

        for (int i = 0; i < _waypointsParent.childCount; i++)
            _waypoints[i] = _waypointsParent.GetChild(i);
    }

    public void Update()
    {
        Transform currentWaypoint = _waypoints[_currentWaypointIndex];
        transform.position = Vector3.MoveTowards(transform.position, currentWaypoint.position, _speed * Time.deltaTime);

        if (transform.position == currentWaypoint.position)
            SetNextWaypoint();
    }

    public Vector3 SetNextWaypoint()
    {
        _currentWaypointIndex = (_currentWaypointIndex + 1) % _waypoints.Length;
        Vector3 nextPosition = _waypoints[_currentWaypointIndex].position;
        Vector3 direction = nextPosition - transform.position;

        if (direction != Vector3.zero)
            transform.forward = direction.normalized;

        return nextPosition;
    }
}