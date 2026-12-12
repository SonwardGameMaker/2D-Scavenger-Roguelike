using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;


public class InputManager : MonoBehaviour, IPlayerController
{
    private Player _player;
    private IGridObjectMoving _characterMoving;

    private Animator _playerAnimator;
    private Controlls _controlls;

    private bool _playersTurn;

    public void Init(IGridObjectMoving characterMoving, ICharacterContainer characterContainer)
    {
        _player = characterContainer.Player;

        _playerAnimator = _player.gameObject.GetComponent<Animator>();
        _controlls = _player.gameObject.GetComponent<Controlls>();

        _characterMoving = characterMoving;

        _playersTurn = false;
    }

    // Public Methods
    public IEnumerator PlayersTurn()
    {
        _playersTurn = true;

        yield return new WaitUntil(() => !_playersTurn);
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        if (!_playersTurn) { return; }
        if (!context.performed) { return; }

        Vector2 moveInput = context.ReadValue<Vector2>();
        Vector2Int direction = new Vector2Int((int)moveInput.x, (int)moveInput.y);

        if (direction == Vector2Int.zero)
        {
            return;
        }

        if (direction.x == 1)
        {
            _controlls.FlipX = false;
        }
        else if (direction.x == -1)
        {
            _controlls.FlipX = true;
        }

        if (_characterMoving.TryMoveGridObject(direction, _player, out IGridEntity collision))
        {
            
        }
        else if (collision != null && collision is IInteractable interactable)
        {
            if (interactable.Interact(_player).GoIntoNode)
            {
                _characterMoving.TryMoveGridObject(direction, _player, out _);
            }
        }
        else if (collision != null && collision is IDamagable damagable)
        {
            StartCoroutine(Attack(damagable));
        }

        EndPlayerTurn();
    }


    // Private Methods
    private void EndPlayerTurn()
    {
        _playersTurn = false;
    }

    private IEnumerator Attack(IDamagable damagable)
    {
        _playerAnimator.SetTrigger("Attack");

        //yield return w

        damagable.TakeDamage(_player.Damage);

        yield return null;
    }
}
