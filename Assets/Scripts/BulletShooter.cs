using System.Collections;
using UnityEngine;

public class BulletShooter : MonoBehaviour
{
    [SerializeField] private float _speedBullet = 5f;
    [SerializeField] private float _shootCooldown = 1f;
    [SerializeField] private Rigidbody _prefabBullet;
    [SerializeField] private Transform _target;

    private  WaitForSeconds _shootDelay;

    public bool IsShoting { get; private set; } = true;

    private void Start()
    {
        _shootDelay = new WaitForSeconds(_shootCooldown);
        StartCoroutine(ShootTarget());
    }

    private IEnumerator ShootTarget()
    {
        while (IsShoting && enabled)
        {
            Vector3 directionBullet = (_target.position - transform.position).normalized;
            Rigidbody bullet = Instantiate(_prefabBullet, transform.position, Quaternion.identity);
            
            bullet.transform.forward = directionBullet;
            bullet.velocity = directionBullet * _speedBullet;

            yield return _shootDelay;
        }
    }
}