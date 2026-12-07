using UnityEngine;

[CreateAssetMenu(fileName = "MassOrbData", menuName = "Scriptable Objects/MassOrbData")]
public class MassOrbData : ScriptableObject
{
    [SerializeField] int ProfileChange;
    public int profileChange => ProfileChange;
}
