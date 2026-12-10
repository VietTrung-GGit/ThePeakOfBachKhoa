
using UnityEngine;

public enum CollectibleType
{
    SchoolPickup,
    CreditOrb,
    CommunityFeather
}

[RequireComponent(typeof(Collider2D))]
public class PlatformerCollectible : MonoBehaviour
{
    [Header("Collectible")]
    [SerializeField] private CollectibleType type;

    private bool collected;

    private int Points
    {
        get
        {
            switch (type)
            {
                case CollectibleType.SchoolPickup:
                    return 10;

                case CollectibleType.CreditOrb:
                    return 1000;

                case CollectibleType.CommunityFeather:
                    return 1200;

                default:
                    return 0;
            }
        }
    }

    private void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;

        Player player = other.GetComponentInParent<Player>();

        if (player == null) return;

        if (ScoreManager.Instance == null)
        {
            Debug.LogError("ScoreManager not found!");
            return;
        }

        collected = true;

        // Register collectible and update score.
        ScoreManager.Instance.RegisterCollectible(type, Points);

        Debug.Log($"{type} collected: +{Points}");

        // Remove collectible from the scene.
        Destroy(gameObject);
    }
}
