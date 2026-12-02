using UnityEngine;
using UnityEngine.InputSystem;

public class HookPoint : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [Header("Hook settings")]
    [SerializeField] private float hookRadius = 5f;
    [SerializeField] private float hookStrength = 10f;
    [SerializeField] private float hookCd = 0f;
    [SerializeField] private float hookCd_duration = 3f;
    
    [Header("Interaction control")]
    [SerializeField] private InputActionAsset playerControls;
    private InputActionMap playerActionMap;
    private InputAction attackAction;

    [Header("Player")]
    [SerializeField] private Player _player;
    void Awake()
    {
        playerActionMap = playerControls.FindActionMap("Player");

        if (playerActionMap != null)
        {
            attackAction = playerActionMap.FindAction("Attack");
        }
    }

    void Update()
    {
        if (hookCd > 0f) {hookCd -= Time.deltaTime;}
        if (attackAction.WasPressedThisFrame())
        {
            hookOn();
        }
    }

    void hookOn()
    {   
        if (hookCd > 0f) return;
        if (Vector2.Distance(_player.transform.position, transform.position) > hookRadius)
        {
            return;
        }

        Vector2 dir = (transform.position - _player.transform.position).normalized;

        //Call Player.applyForce with this dir and hookStrength

        hookCd = hookCd_duration;
    }
}
