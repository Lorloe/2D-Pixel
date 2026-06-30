using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHandler : MonoBehaviour
{
    public FrameInput FrameInput { get; private set; }
    
    private InputSystem_Actions _playerInputActions;
    private InputAction _moveAction;
    private InputAction _dashAction;
    private InputAction _inventoryAction;
    private Vector2 _mouseScreenPosition;
    private int _selectedInventorySlot;

    private void Awake()
    {
        _playerInputActions = new InputSystem_Actions();

        _moveAction = _playerInputActions.Movement.Move;
        _dashAction = _playerInputActions.Combat.Dash;
        _inventoryAction = _playerInputActions.Inventory.Keyboard;
    }

    private void OnEnable()
    {
        if (_playerInputActions != null)
        {
            _playerInputActions.Enable();
        }

        if (_inventoryAction != null)
        {
            _inventoryAction.performed += OnInventoryPerformed;
        }
    }

    private void OnDisable()
    {
        if (_inventoryAction != null)
        {
            _inventoryAction.performed -= OnInventoryPerformed;
        }

        if (_playerInputActions != null)
        {
            _playerInputActions.Disable();
        }
    }

    private void Update()
    {
        FrameInput = GatherInput();
    }

    public FrameInput GatherInput()
    {
        FrameInput frameInput = new FrameInput
        {
            Move = _moveAction != null ? _moveAction.ReadValue<Vector2>() : Vector2.zero,
            Dash = _dashAction != null && _dashAction.WasPressedThisFrame(),
            MouseScreenPosition = Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero,
            InventorySlot = _selectedInventorySlot
        };

        _selectedInventorySlot = 0;

        return frameInput;
    }

    private void OnInventoryPerformed(InputAction.CallbackContext context)
    {
        if (context.control == null)
        {
            return;
        }

        if (int.TryParse(context.control.displayName, out int slotNumber))
        {
            _selectedInventorySlot = slotNumber;
        }
    }
}

public struct FrameInput
{
    public Vector2 Move;
    public bool Dash;
    public Vector2 MouseScreenPosition;
    public int InventorySlot;
}
