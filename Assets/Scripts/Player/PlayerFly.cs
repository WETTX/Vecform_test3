using System;
using Physics;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Movement
{
    public class PlayerFly : MonoBehaviour
    {
        public static PlayerFly Instance { get; private set; }

        public Action OnFlyStarted;
        public Action OnFlyCanceled;

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            PlayerInput.Instance.inp.Player.Fly.started += Fly;
            PlayerInput.Instance.inp.Player.Fly.canceled += Fly;
        }

        private void OnDestroy()
        {
            PlayerInput.Instance.inp.Player.Fly.started -= Fly;
            PlayerInput.Instance.inp.Player.Fly.canceled -= Fly;
        }

        private void Fly(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                PlayerPhysicsGravity.Instance.zeroGravity = true;

                PlayerPhysicsForces.Instance.ZeroVerticalImpulses();

                OnFlyStarted?.Invoke();
            }
            else if (context.canceled)
            {
                PlayerPhysicsGravity.Instance.zeroGravity = false;

                OnFlyCanceled?.Invoke();
            }
        }
    }
}
