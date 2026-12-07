using UnityEngine;

public class Projectile : MonoBehaviour
{
    private Enemy _target;
    private float _damage;
    private float _speed;

    public void Setup(Enemy target, float damage, float speed)
    {
        _target = target;
        _damage = damage;
        _speed = speed;
    }

    private void Update()
    {
        if (_target == null || !_target.IsAlive)
        {
            Destroy(gameObject);
            return;
        }

        transform.position = Vector3.MoveTowards(transform.position, _target.transform.position, _speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, _target.transform.position) < 0.2f)
        {
            _target.TakeDamage(_damage);
            Destroy(gameObject);
        }
    }
}