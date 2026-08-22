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

        [SerializeField] private float _moveSpeed = 33;
        [SerializeField] private float _jumpScale = 20;
        [SerializeField] private float _canceledJumpMultiplier = 0.3f; // какая часть импульса прыжка остается при досрочном отпускании кнопки прыжка
        [SerializeField] private bool _debug;

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            // не в onEnable из-за порядка выполнения
            PlayerInput.Instance.inp.Player.Jump.canceled += CancelJump;
        }

        private void OnDestroy()
        {
            // не в onDisable из-за порядка выполнения
            PlayerInput.Instance.inp.Player.Jump.canceled -= CancelJump;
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

            PlayerPhysicsForces.Instance.ApplyForce(moveVector * _moveSpeed, FMode.Force);
        }
    }
}
