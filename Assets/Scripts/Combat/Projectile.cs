using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float lifeTime = 3f;
    [SerializeField] private GameObject hitEffectPrefab;

    private Vector3 direction;
    private float speed;
    private int damage;
    private bool initialized;

    public void Init(Vector3 targetPoint, float projectileSpeed, int projectileDamage)
    {
        direction = targetPoint - transform.position;
        direction.y = 0f;
        direction = direction.normalized;

        speed = projectileSpeed;
        damage = projectileDamage;
        initialized = true;

        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        if (!initialized)
            return;

        transform.position += direction * speed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        EnemyHealth enemy = other.GetComponentInParent<EnemyHealth>();

        if (enemy == null)
            return;

        enemy.TakeDamage(damage);

        if (hitEffectPrefab != null)
            Instantiate(hitEffectPrefab, transform.position, Quaternion.identity);

        Destroy(gameObject);
    }
}