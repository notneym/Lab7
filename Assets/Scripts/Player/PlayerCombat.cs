using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [SerializeField] private Projectile projectilePrefab;
    [SerializeField] private Transform shootPoint;
    [SerializeField] private float projectileSpeed = 16f;
    [SerializeField] private int damage = 1;
    [SerializeField] private float cooldown = 0.4f;

    private float lastShootTime;

    public void ShootAt(Transform target)
    {
        if (Time.time < lastShootTime + cooldown)
            return;

        if (projectilePrefab == null || shootPoint == null || target == null)
            return;

        lastShootTime = Time.time;

        Vector3 lookDirection = target.position - transform.position;
        lookDirection.y = 0f;

        if (lookDirection.sqrMagnitude > 0.01f)
            transform.forward = lookDirection.normalized;

        Projectile projectile = Instantiate(
            projectilePrefab,
            shootPoint.position,
            Quaternion.identity
        );

        projectile.Init(target.position, projectileSpeed, damage);
    }
}