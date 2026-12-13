using UnityEngine;
using UnityEngine.Serialization;

[RequireComponent(typeof(SpriteRenderer))]
public class BookEnemy : Enemy
{
    [Tooltip("Initial position of the book when the game is booted")]
    [SerializeField] private Vector3 _initPos;

    [Tooltip("The speed of the slam when player detected")]
    [Min(0.01f)]
    [SerializeField] private float _slamSpd = 5f;

    [Tooltip("The range of the attack")]
    [Min(0f)]
    [SerializeField] private float _slamRange = 10f;

    [Tooltip("Minimum time between attack starts while the player remains in range")]
    [Min(0f)]
    [SerializeField] private float _attackCooldown = 1f;

    [Tooltip("Ground layer mask used to stop the slam at the floor")]
    [FormerlySerializedAs("_sensor")]
    [SerializeField] private GroundSensor groundSensor;

    private bool _isAttacking;
    private bool _isReturning;
    private SpriteRenderer _spriteRenderer;
    private ContactFilter2D _groundFilter;
    private readonly RaycastHit2D[] _groundHits = new RaycastHit2D[1];
    private float _nextAttackTime;

    void Awake()
    {
        _initPos = transform.position;
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _groundFilter = new ContactFilter2D();
        _groundFilter.SetLayerMask(groundSensor.raycastMask);
        _groundFilter.useTriggers = false;
    }

    protected override void UpdateLogic()
    {
        if (_isAttacking)
        {
            Vector3 slamTarget = _initPos + Vector3.down * _slamRange;
            Vector3 nextPosition = Vector3.MoveTowards(
                transform.position,
                slamTarget,
                _slamSpd * Time.deltaTime);

            float stepDistance = transform.position.y - nextPosition.y;
            Bounds bounds = _spriteRenderer.bounds;
            int hitCount = Physics2D.BoxCast(
                bounds.center,
                bounds.size,
                0f,
                Vector2.down,
                _groundFilter,
                _groundHits,
                stepDistance);

            if (hitCount > 0)
            {
                float safeDistance = Mathf.Max(
                    0f,
                    _groundHits[0].distance - Physics2D.defaultContactOffset);
                transform.position += Vector3.down * safeDistance;
                _isAttacking = false;
                _isReturning = true;
                return;
            }

            transform.position = nextPosition;
            if (transform.position == slamTarget)
            {
                _isAttacking = false;
                _isReturning = true;
            }
        }
        else if (_isReturning)
        {
            returnToInit();
        }
    }

    public void OnAttackRangeEnter(OnTriggerDelegation delegation)
    {
        TryStartAttack(delegation);
    }

    public void OnAttackRangeStay(OnTriggerDelegation delegation)
    {
        TryStartAttack(delegation);
    }

    private void TryStartAttack(OnTriggerDelegation delegation)
    {
        if (delegation.Other == null || !delegation.Other.CompareTag("Player"))
        {
            return;
        }

        if (!_isAttacking && !_isReturning && Time.time >= _nextAttackTime)
        {
            _isAttacking = true;
            _nextAttackTime = Time.time + _attackCooldown;
        }
    }

    void returnToInit()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            _initPos,
            0.5f * _slamSpd * Time.deltaTime);

        if (transform.position == _initPos)
        {
            _isReturning = false;
        }
    }
}


