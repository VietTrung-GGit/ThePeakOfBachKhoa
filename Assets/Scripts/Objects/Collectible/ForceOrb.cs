using Unity.VisualScripting;
using UnityEditor.Callbacks;
using UnityEngine;

public class ForceOrb : Collectible
{
    [SerializeField] private ForceOrbData forceOrbData;
    protected override void OnPickUp(Player player)
    {
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();

        float jumpImpulse = rb.mass * (forceOrbData.getPow() - rb.linearVelocityY);

        rb.AddForce(Vector2.up*jumpImpulse, ForceMode2D.Impulse);
    }
}
