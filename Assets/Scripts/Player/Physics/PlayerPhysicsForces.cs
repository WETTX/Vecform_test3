using System;
using UnityEngine;

namespace Physics
{
    public enum FMode // как ForceMode2D но с доп. режимами
    {
        // силы
        Force,
        GravityForce,

        // импульсы
        Impulse,
        JumpImpulse
    }

    public enum ImpFMode // FMode но только импульсы
    {
        Impulse,
        JumpImpulse
    }

    /// <summary>
    /// хранит силы и их методы, применяет силы и управляет скоростью
    /// </summary>
    public class PlayerPhysicsForces : MonoBehaviour
    {
        public static PlayerPhysicsForces Instance { get; private set; }

        [SerializeField]
        [Tooltip("чем БОЛЬШЕ, тем МЕДЛЕННЕЕ угасание")][Range(0.01f, 0.99f)] private float _impulseDecayMultiplier = 0.5f;
        [SerializeField]
        [Tooltip("чем БОЛЬШЕ, тем МЕДЛЕННЕЕ угасание")][Range(0.01f, 0.99f)] private float _jumpDecayMultiplier = 0.5f;
        [SerializeField]
        [Tooltip("чем БОЛЬШЕ, тем МЕДЛЕННЕЕ угасание")][Range(0.01f, 0.99f)] private float _fastJumpDecayMultiplier = 0.8f;
        [SerializeField] private bool _debug = true;

        private Vector2 _force; // силы всегда хранятся именно в виде когда УЖЕ УМНОЖЕНО на Time.fixedDeltaTime
        private Vector2 _gravityForce; // силы всегда хранятся именно в виде когда УЖЕ УМНОЖЕНО на Time.fixedDeltaTime
        private Vector2 _impulse;
        private Vector2 _jumpImpulse;
        private bool _isAlive = true;

        private Rigidbody2D rb;

        public Vector2 totalForce => _force + _gravityForce + _impulse + _jumpImpulse;
        public Vector2 Force => _force; // для физики
        public Vector2 JumpImpulse => _jumpImpulse; // для проверки в PlayerComfortJump

        private void Awake()
        {
            Instance = this;

            rb = GetComponent<Rigidbody2D>();
        }

        private void Start()
        {
            PlayerLife.Instanse.OnPlayerDeath += Death;
            PlayerLife.Instanse.OnPlayerRespawn += Respawn;
        }

        private void OnDisable()
        {
            PlayerLife.Instanse.OnPlayerDeath -= Death;
            PlayerLife.Instanse.OnPlayerRespawn -= Respawn;
        }

        private void FixedUpdate()
        {
            UpdatePhysics();

            UpdateDebug();
        }

        public void ApplyForce(Vector2 apliedForce, FMode fMode) // увеличивает силу или импульс
        {
            switch (fMode)
            {
                case FMode.Force:
                    _force += apliedForce * Time.fixedDeltaTime;
                    break;

                case FMode.GravityForce:
                    _gravityForce += apliedForce * Time.fixedDeltaTime;
                    break;

                case FMode.Impulse:
                    _impulse += apliedForce;
                    break;

                case FMode.JumpImpulse:
                    _jumpImpulse += apliedForce;
                    break;
            }
        }

        public void MultiplyJumpImpulse(float multiplyer) // умножает импульс прыжка
        {
            _jumpImpulse *= multiplyer;
        }

        public void ZeroVerticalImpulses() // обнуляет импульсы и импульс прыжка по вертикали
        {
            _impulse = Vector2.zero;
            _jumpImpulse = Vector2.zero;
        }

        public void LimitByUpperVerticalImpulses(float limit) // делает импульс и прыжок по вертикали НЕ БОЛЬШЕ ЛИМИТА
        {
            _impulse.y = MathF.Min(_impulse.y, limit);
            _jumpImpulse.y = MathF.Min(_jumpImpulse.y, limit);
        }

        public void LimitByLowerVerticalImpulses(float limit) // делает импульс и прыжок по вертикали НЕ МЕНЬШЕ ЛИМИТА
        {
            _impulse.y = MathF.Max(_impulse.y, limit);
            _jumpImpulse.y = MathF.Max(_jumpImpulse.y, limit);
        }

        private void UpdatePhysics()
        {
            // применение сил
            if (_isAlive)
            {
                rb.linearVelocity = totalForce * 10; // * 10 чтобы не вводить большие числа
            }

            if (_debug)
            {
                Debug.Log(totalForce);
            }

            // затухание
            DecayImpulses();

            // обнуление чтобы не накапливалось
            ZeroForces();
        }

        private void ZeroImpulses() // обнуляет все импульсы
        {
            _impulse = Vector2.zero;
            _jumpImpulse = Vector2.zero;
        }

        private void DecayImpulses() // затухание импульсов и прыжка
        {
            // затухание обычных импульсов
            _impulse *= _impulseDecayMultiplier;

            // затухание импульса прыжка
            if (PlayerPhysicsGeneral.Instance.IsFalling)
            {
                _jumpImpulse *= _jumpDecayMultiplier;
            }
            else
            {
                _jumpImpulse *= _fastJumpDecayMultiplier;
            }
        }

        private void ZeroForces() // обнуляет силы и силу гравитации
        {
            _force = Vector2.zero;
            _gravityForce = Vector2.zero;
        }

        private void Death()
        {
            _isAlive = false;

            ZeroImpulses();
            ZeroForces();

            rb.linearVelocity = Vector2.zero;
        }

        private void Respawn()
        {
            _isAlive = true;
        }

        private void UpdateDebug()
        {
            if (_debug)
            {

            }
        }
    }
}