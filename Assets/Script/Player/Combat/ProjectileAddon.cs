using UnityEngine;

public class ProjectileAddon : MonoBehaviour
{
    public float damage;

    //Timer for the duration the projectile is alive
    public float timer;
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.TryGetComponent<Enemy>(out Enemy enemy))
        {
            enemy.TakeDamage(damage);
        }
        Destroy(gameObject, timer);
    }
}

