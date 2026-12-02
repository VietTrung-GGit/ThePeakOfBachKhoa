using UnityEngine;

[CreateAssetMenu(fileName = "ForceOrbData", menuName = "Scriptable Objects/ForceOrbData")]
public class ForceOrbData : ScriptableObject
{
    [SerializeField] private float forcePower = 5f;

    public float getPow()
    {
        return forcePower;
    }
}
