using UnityEngine;

public class Breakables : MonoBehaviour, IBreakable
{
    private bool isBroken = false;

    public void Break()
    {
        if (isBroken) return;

        isBroken = true;
        Destroy(gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag("Player"))
            return;

        Player player = collision.collider.GetComponentInParent<Player>();

        if (player != null && player.IsSuperSprinting)
        {
            Break();
        }
    }
}