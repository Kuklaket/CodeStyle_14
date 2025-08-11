using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BulletShooter : MonoBehaviour
{
    [SerializeField] private float _speedBullet;
    [SerializeField] private float _shootCooldown;
    [SerializeField] private GameObject _prefabBullet;
    [SerializeField] private Transform _target;

    void Start()
    {
        StartCoroutine(ShootTarget());
    }

    private IEnumerator ShootTarget()
    {
        bool isWork = true;

        while (isWork)
        {
            Vector3 directionBullet = (_target.position - transform.position).normalized;
            GameObject newBullet = Instantiate(_prefabBullet, transform.position, Quaternion.identity);

            newBullet.transform.forward = directionBullet;

            if (newBullet.TryGetComponent<Rigidbody>(out Rigidbody rigidbody))
            {
                rigidbody.velocity = directionBullet * _speedBullet;
            }

            yield return new WaitForSeconds(_shootCooldown);
        }
    }
}