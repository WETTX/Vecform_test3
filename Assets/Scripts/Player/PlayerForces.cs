using System;
using System.Runtime.CompilerServices;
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

    /// <summary>
    /// хранит силы и их методы
    /// </summary>
    public class PlayerForces : MonoBehaviour
    {
        public static PlayerForces Instance { get; private set; }

        [SerializeField] private float _impulseDecayVelocity = 0.5f;
        [SerializeField] private float _jumpDecayVelocity = 0.5f;
        [SerializeField] private float _fastJumpDecayVelocity = 0.8f;
        [Space(5)]
        private bool _debug = true;

        public Vector2 force { get; private set; } // силы всегда хранятся именно в виде когда УЖЕ УМНОЖЕНО на Time.fixedDeltaTime; public для физики
        private Vector2 _gravityForce; // силы всегда хранятся именно в виде когда УЖЕ УМНОЖЕНО на Time.fixedDeltaTime
        private Vector2 _impulse;
        public Vector2 jumpImpulse { get; private set; } // public для проверки в PlayerComfortJump

        public Vector2 totalForce => force + _gravityForce + _impulse + jumpImpulse;

        private void Awake()
        {
            Instance = this;
        }

        public void ApplyForce(Vector2 apliedForce, FMode fMode) // увеличивает силу или импульс
        {
            switch (fMode)
            {
                case FMode.Force:
                    force += apliedForce * Time.fixedDeltaTime;
                    break;

                case FMode.GravityForce:
                    _gravityForce += apliedForce * Time.fixedDeltaTime;
                    break;

                case FMode.Impulse:
                    _impulse += apliedForce;
                    break;

                case FMode.JumpImpulse:
                    jumpImpulse += apliedForce;
                    break;
            }
        }

        public void MultiplyJumpImpulse(float multiplyer) // умножает импульс прыжка
        {
            jumpImpulse *= multiplyer;
        }

        public void ZeroForces() // обнуляет силы и силу гравитации
        {
            force = Vector2.zero;
            _gravityForce = Vector2.zero;
        }

        public void ZeroImpulses() // обнуляет импульсы и импульс прыжка
        {
            _impulse = Vector2.zero;
            jumpImpulse = Vector2.zero;
        }


        public void DecayImpulses() // затухание импульсов и прыжка
        {
            // затухание обычных импульсов
            _impulse = Vector2.Lerp(_impulse, Vector2.zero, _impulseDecayVelocity);

            // затухание импульса прыжка
            if (!PlayerPhysics.Instance.IsFalling)
            {
                jumpImpulse = Vector2.Lerp(jumpImpulse, Vector2.zero, _jumpDecayVelocity);
            }
            else
            {
                jumpImpulse = Vector2.Lerp(jumpImpulse, Vector2.zero, _fastJumpDecayVelocity);
            }
        }

        private void UpdateDebug()
        {
            if (_debug)
            {

            }
        }
    }
}