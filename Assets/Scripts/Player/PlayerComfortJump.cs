using UnityEngine;
using UnityEngine.InputSystem;
using Physics;

/// <summary>
/// буфер и койот-тайм прыжка
/// </summary>
public class PlayerComfortJump : MonoBehaviour
{
    public static PlayerComfortJump Instance { get; private set; }

    [SerializeField] private float _bufferTime = 0.08f;
    [SerializeField] private float _coyoteTime = 0.09f;

    private float _bufferTimeCounter;
    public float _coyoteTimeCounter;

    public bool IsMustJump => _bufferTimeCounter > 0; // хочет ли прыгнуть
    public bool IsCanJump => (_coyoteTimeCounter > 0 || PlayerPhysics.Instance.IsGrounded()) && PlayerForces.Instance.jumpImpulse == Vector2.zero; // может ли прыгнуть; последнее условие чтобы не было дабл-прыжка

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        PlayerInput.Instance.inp.Player.Jump.started += OnJumpButton;
        PlayerInput.Instance.inp.Player.Jump.canceled += OnJumpButton;

        // PlayerPhysics.Instance.OnJustBeginFalling += OnJustNotIsGrounded;
    }

    private void FixedUpdate()
    {
        UpdateBufferTimeCounter();
        UpdateCoyoteTimeCounter();
    }

    private void OnDestroy()
    {
        PlayerInput.Instance.inp.Player.Jump.started -= OnJumpButton;
        PlayerInput.Instance.inp.Player.Jump.canceled -= OnJumpButton;

        // PlayerPhysics.Instance.OnJustBeginFalling -= OnJustNotIsGrounded;
    }

    public void ZeroTimeCounters()
    {
        _bufferTimeCounter = 0;
        _coyoteTimeCounter = 0;
    }

    private void OnJumpButton(InputAction.CallbackContext context) // нажатие кнопки прыжка
    {
        if (context.started)
        {
            _bufferTimeCounter = _bufferTime;
        }
    }

    private void UpdateBufferTimeCounter() // уменьшает таймер буфера
    {
        _bufferTimeCounter -= Time.fixedDeltaTime;
    }

    private void UpdateCoyoteTimeCounter() // обновляет таймер койота
    {
        if (PlayerPhysics.Instance.IsGrounded())
        {
            _coyoteTimeCounter = _coyoteTime;
        }
        else
        {
            _coyoteTimeCounter -= Time.fixedDeltaTime;
        }
    }
}
