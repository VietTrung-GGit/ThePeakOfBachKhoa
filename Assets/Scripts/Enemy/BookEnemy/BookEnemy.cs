using UnityEngine;

public class BookEnemy : Enemy
{
    [Tooltip("The speed of the slam when player detected")]
    [Min(0.01f)]
    [SerializeField] private float _slamSpd = 5f;

    [Tooltip("The range of the attack")]
    [Min(0f)]
    [SerializeField] private float _slamRange = 10f;

    private Player _player;
    private Vector3 _attackStartPosition;
    private bool _isAttacking;
    private bool _isReturning;
    private bool _hasAttackedPlayer;

    protected override void UpdateLogic()
    {
        if (_player == null)
        {
            _player = FindFirstObjectByType<Player>();
        }

        if (_isAttacking)
        {
            attackPlayer();
            return;
        }

        if (_player == null)
        {
            return;
        }

        bool playerInRange = Vector2.Distance(transform.position, _player.transform.position) <= _slamRange;
        if (!playerInRange)
        {
            _hasAttackedPlayer = false;
            return;
        }

        if (!_hasAttackedPlayer)
        {
            _hasAttackedPlayer = true;
            _attackStartPosition = transform.position;
            _isAttacking = true;
            attackPlayer();
        }
    }

    void attackPlayer()
    {
        Vector3 targetPosition = _isReturning
            ? _attackStartPosition
            : _attackStartPosition + Vector3.down * _slamRange;

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            _slamSpd * Time.deltaTime);

        if (transform.position == targetPosition)
        {
            if (_isReturning)
            {
                _isAttacking = false;
                _isReturning = false;
            }
            else
            {
                _isReturning = true;
            }
        }
    }
}


