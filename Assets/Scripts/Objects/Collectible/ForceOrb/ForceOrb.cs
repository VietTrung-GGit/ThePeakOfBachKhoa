using Unity.VisualScripting;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;

public class ForceOrb : Collectible
{
    [SerializeField] private ForceOrbData forceOrbData;
    protected override void OnPickUp(Player player)
    {
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();

        float forceImpulse = rb.mass * forceOrbData.ForcePower;
        rb.linearVelocity=Vector2.zero;

        rb.AddForce(forceOrbData.Direction*forceImpulse, ForceMode2D.Impulse);
    }

    void OnDrawGizmos()
    {
        Gizmos.DrawLine(this.transform.position, this.transform.position + (Vector3)forceOrbData.Direction);
    }
}
