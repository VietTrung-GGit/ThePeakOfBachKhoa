using UnityEngine;

[CreateAssetMenu(fileName = "ForceOrbData", menuName = "Scriptable Objects/ForceOrbData")]
public class ForceOrbData : ScriptableObject
{
    private enum ForceDirection
    {
        Up,
        UpRight,
        Right,
        DownRight,
        Down,
        DownLeft,
        Left,
        UpLeft
    }

    private static readonly Vector2[] directions =
    {
        Vector2.up,
        Vector2.up + Vector2.right,
        Vector2.right,
        Vector2.down + Vector2.right,
        Vector2.down,
        Vector2.down + Vector2.left,
        Vector2.left,
        Vector2.left + Vector2.up
    };

    [SerializeField] private float forcePower = 30.0f;
    [SerializeField] private ForceDirection direction = ForceDirection.Up;

    public float ForcePower => forcePower;
    public Vector2 Direction => directions[(int)direction];
}
