using UnityEngine;

public enum ZoneType
{
    Road,
    Field,
    Swamp
}

public class MovementZone : MonoBehaviour
{
    [SerializeField] private ZoneType zoneType;
    [SerializeField] private float playerSpeed = 8f;

    private void OnCollisionEnter(Collision collision)
    {
        HandlePlayer(collision.gameObject);
        HandleEnemy(collision.gameObject);
    }

    private void OnCollisionStay(Collision collision)
    {
        HandlePlayer(collision.gameObject);
        HandleEnemy(collision.gameObject);
    }

    private void HandlePlayer(GameObject obj)
    {
        PlayerController player = obj.GetComponent<PlayerController>();

        if (player == null)
            return;

        player.SetSpeed(playerSpeed);
    }

    private void HandleEnemy(GameObject obj)
    {
        EnemyController enemy = obj.GetComponent<EnemyController>();

        if (enemy == null)
            return;

        bool canMove = CanEnemyMoveHere(enemy);
        enemy.SetCanMove(canMove);
    }

    private bool CanEnemyMoveHere(EnemyController enemy)
    {
        if (zoneType == ZoneType.Road)
            return true;

        if (zoneType == ZoneType.Field && enemy.AllowedArea == EnemyAreaType.Field)
            return true;

        if (zoneType == ZoneType.Swamp && enemy.AllowedArea == EnemyAreaType.Swamp)
            return true;

        return false;
    }
}