using System.Collections;
using UnityEngine;

public class PlayerController : Singleton<PlayerController>
{
    public bool FacingLeft { get { return _facingLeft; } /*set { _facingLeft = value; }*/ }

    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private float _dashSpeed = 5f;
    [SerializeField] private TrailRenderer _myTrailRender;
    [SerializeField] private Transform _weaponCollider;  //assign GameObject in hierarchy for accessing in the sword class

    private PlayerInputHandler _playerInputHandler;
    private FrameInput _frameInput;
    private Vector2 _movement;
    private Rigidbody2D _rb;
    private Animator _myAnimator;
    private SpriteRenderer _mySpriteRender;
    private Knockback _knockback;
    private float _startingMoveSpeed;

    private bool _facingLeft = false;
    private bool _isDashing = false;

    // public bool GetFacingLeft() {
    //     return facingLeft;
    // }

    protected override void Awake() 
    {
        base.Awake();

        // Instance = this;    //Singleton
        _rb = GetComponent<Rigidbody2D>();
        _myAnimator = GetComponent<Animator>();
        _mySpriteRender = GetComponent<SpriteRenderer>();
        _knockback = GetComponent<Knockback>();
        _playerInputHandler = GetComponent<PlayerInputHandler>();
    }

    private void Start() 
    {
        _startingMoveSpeed = _moveSpeed;
        if (ActiveInventory.Instance != null)
        {
            ActiveInventory.Instance.EquipStartingWeapon();
        }
    }

    private void Update() 
    {
        GatherInput();
        PlayerInput();

        if (_frameInput.Dash)
        {
            Dash();
        }

        if (_frameInput.InventorySlot > 0 && ActiveInventory.Instance != null)
        {
            ActiveInventory.Instance.ToggleActiveSlot(_frameInput.InventorySlot);
        }
    }

    private void FixedUpdate() 
    {
        AdjustPlayerFacingDirection();
        Move();
    }

    private void GatherInput()
    {
        _frameInput = _playerInputHandler != null
            ? _playerInputHandler.GatherInput()
            : default;
    }

    public Transform GetWeaponCollider() {
        return _weaponCollider;
    }

    private void PlayerInput() {
        _movement = _frameInput.Move;
        if (_myAnimator != null)
        {
            _myAnimator.SetFloat("moveX", _movement.x);
            _myAnimator.SetFloat("moveY", _movement.y);
        }
    }

    private void Move() 
    {
        bool isKnockedBack = _knockback != null && _knockback.GettingKnockedBack;
        bool isDead = PlayerHealth.Instance != null && PlayerHealth.Instance.IsDead;

        if (isKnockedBack || isDead) 
        {
            return;
        }

        if (_rb == null)
        {
            return;
        }

        _rb.MovePosition(_rb.position + _movement * (_moveSpeed * Time.fixedDeltaTime));
    }

    private void AdjustPlayerFacingDirection() 
    {
        if (Camera.main == null || _mySpriteRender == null)
        {
            return;
        }

        Vector3 mousePos = _frameInput.MouseScreenPosition;
        Vector3 playerScreenPoint = Camera.main.WorldToScreenPoint(transform.position);

        // flip player sprite
        if(mousePos.x < playerScreenPoint.x) 
        {
            _mySpriteRender.flipX = true;
            _facingLeft = true;
        } 
        else 
        {
            _mySpriteRender.flipX = false;
            _facingLeft = false;
        }
    }

    private void Dash() 
    {
        if (!_isDashing && Stamina.Instance != null && Stamina.Instance.CurrentStamina > 0) 
        {
            Stamina.Instance.UseStamina();
            _isDashing = true;
            _moveSpeed *= _dashSpeed;
            if (_myTrailRender != null)
            {
                _myTrailRender.emitting = true;
            }
            StartCoroutine(EndDashRoutine());
        }
    }

    private IEnumerator EndDashRoutine() 
    {
        float dashTime = 0.2f;
        float dashCD = 0.25f;
        yield return new WaitForSeconds(dashTime);
        _moveSpeed = _startingMoveSpeed;
        if (_myTrailRender != null)
        {
            _myTrailRender.emitting = false;
        }
        yield return new WaitForSeconds(dashCD);
        _isDashing = false;
    }
}
