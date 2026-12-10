using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Sword : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Attack enemy
        Enemy enemy = other.GetComponentInParent<Enemy>();

        if (enemy != null)
        {
            enemy.Defeat();
            return;
        }

        // Break weak blocks
        Breakables breakable =
            other.GetComponentInParent<Breakables>();

        if (breakable != null)
        {
            breakable.Break();
        }
    }
}