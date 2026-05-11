using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float defaultSpeed = 8f;
    [SerializeField] private float rotationSpeed = 12f;
    [SerializeField] private float stopDistance = 0.3f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask enemyLayer;

    private CharacterController controller;
    private Camera mainCamera;
    private Vector3 targetPosition;
    private bool hasTarget;
    private float currentSpeed;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        mainCamera = Camera.main;
        currentSpeed = defaultSpeed;
        targetPosition = transform.position;
    }

    private void Update()
    {
        HandleClick();
        Move();
    }

    private void HandleClick()
    {
        if (!Input.GetMouseButtonDown(0))
            return;

        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit enemyHit, 200f, enemyLayer))
        {
            EnemyHealth enemy = enemyHit.collider.GetComponentInParent<EnemyHealth>();

            if (enemy != null)
            {
                GetComponent<PlayerCombat>().ShootAt(enemy.transform);
            }

            return;
        }

        if (Physics.Raycast(ray, out RaycastHit groundHit, 200f, groundLayer))
        {
            targetPosition = groundHit.point;
            hasTarget = true;
        }
    }

    private void Move()
    {
        if (!hasTarget)
            return;

        Vector3 direction = targetPosition - transform.position;
        direction.y = 0f;

        if (direction.magnitude <= stopDistance)
        {
            hasTarget = false;
            return;
        }

        controller.SimpleMove(direction.normalized * currentSpeed);

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Lerp(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }

    public void SetSpeed(float speed)
    {
        currentSpeed = speed;
    }

    public void ResetSpeed()
    {
        currentSpeed = defaultSpeed;
    }
}