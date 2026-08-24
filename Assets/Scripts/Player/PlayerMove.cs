using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using Physics;

namespace Movement
{
    /// <summary>
    /// обрабатывает передвижение, обрабатывает прыжок и хранит их параметры
    /// </summary>
    public class PlayerMove : MonoBehaviour
    {
        public static PlayerMove Instance { get; private set; }

        [SerializeField] private float _moveSpeed = 400;
        [SerializeField] private float _jumpScale = 50;
        [SerializeField] private float _canceledJumpMultiplier = 0.3f; // какая часть импульса прыжка остается при досрочном отпускании кнопки прыжка
        [SerializeField] private Transform _spawnPointPosition;
        [SerializeField] private float _flySpeedUpMultiplier;
        [SerializeField] private bool _debug;

        private float _currentMoveSpeed = 33;

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            _currentMoveSpeed = _moveSpeed;

            // не в onEnable из-за порядка выполнения
            PlayerInput.Instance.inp.Player.Jump.canceled += CancelJump;

            PlayerLife.Instanse.OnPlayerRespawn += Respawn;

            PlayerFly.Instance.OnFlyStarted += FlySpeedUp;
            PlayerFly.Instance.OnFlyCanceled += SetDefaultSpeed;
        }

        private void OnDestroy()
        {
            // не в onDisable из-за порядка выполнения
            PlayerInput.Instance.inp.Player.Jump.canceled -= CancelJump;

            PlayerLife.Instanse.OnPlayerRespawn -= Respawn;

            PlayerFly.Instance.OnFlyStarted -= FlySpeedUp;
            PlayerFly.Instance.OnFlyCanceled -= SetDefaultSpeed;
        }

        private void FixedUpdate()
        {
            if (PlayerComfortJump.Instance.IsMustJump && PlayerComfortJump.Instance.IsCanJump)
            {
                StartJump();
            }

            MoveHandle();
        }

        public void StartJump()
        {
            PlayerPhysicsForces.Instance.ApplyForce(_jumpScale * Vector2.up, FMode.JumpImpulse);

            if (_debug)
            {
                Debug.Log($"coyote: {PlayerComfortJump.Instance._coyoteTimeCounter}");
            }

            PlayerComfortJump.Instance.ZeroTimeCounters(); // чтобы обнулить буфер
        }

        private void CancelJump(InputAction.CallbackContext context)
        {
            if (!PlayerPhysicsGeneral.Instance.IsFalling)
            {
                PlayerPhysicsForces.Instance.MultiplyJumpImpulse(_canceledJumpMultiplier);
            }

            PlayerComfortJump.Instance.ZeroTimeCounters(); // чтобы не было дабл-прыжка из-за койота и не было ненужного прыжка из-за буфера
        }

        private void MoveHandle() // передвижение (не прыжок)
        {
            Vector2 moveVector = PlayerInput.Instance.inp.Player.Move.ReadValue<Vector2>();

            PlayerPhysicsForces.Instance.ApplyForce(moveVector * _currentMoveSpeed, FMode.Force);
        }

        private void Respawn() // телепортирует на точку респавна
        {
            if (_spawnPointPosition != null)
            {
                transform.position = _spawnPointPosition.position;
            }
        }

        private void FlySpeedUp() // ускоряет игрока на конкретный множитель
        {
            _currentMoveSpeed *= _flySpeedUpMultiplier;
        }

        private void SetDefaultSpeed() // устанавливает скорость игрока на изначальную
        {
            _currentMoveSpeed = _moveSpeed;
        }
    }
}
