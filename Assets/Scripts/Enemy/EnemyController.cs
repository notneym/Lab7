using UnityEngine;

public enum EnemyAreaType
{
    Field,
    Swamp
}

public class EnemyController : MonoBehaviour
{
    [SerializeField] private float speed = 4f;
    [SerializeField] private float stopDistance = 1.5f;
    [SerializeField] private int damage = 1;
    [SerializeField] private float attackCooldown = 1f;
    [SerializeField] private EnemyAreaType allowedArea;

    private Transform player;
    private bool canMove = true;
    private float lastAttackTime;

    public EnemyAreaType AllowedArea => allowedArea;

    private void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
            player = playerObject.transform;
    }

    private void Update()
    {
        if (player == null)
            return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance > stopDistance)
            MoveToPlayer();
        else
            AttackPlayer();
    }

    private void MoveToPlayer()
    {
        if (!canMove)
            return;

        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        transform.position += direction.normalized * speed * Time.deltaTime;

        if (direction.sqrMagnitude > 0.01f)
            transform.forward = direction.normalized;
    }

    private void AttackPlayer()
    {
        if (Time.time < lastAttackTime + attackCooldown)
            return;

        lastAttackTime = Time.time;

        PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();

        if (playerHealth != null)
            playerHealth.TakeDamage(damage);
    }

    public void SetCanMove(bool value)
    {
        canMove = value;
    }
}