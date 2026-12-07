using Unity.VisualScripting;
using UnityEngine;

public class MassOrb : Collectible
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField]  private  MassOrbData massOrbData;
    protected override void OnPickUp(Player player)
    {
        if (massOrbData == null)
        {
            Debug.Log("No mass data");
            return;
        }

        player.changeProfile(massOrbData.profileChange);
    }
    
}
