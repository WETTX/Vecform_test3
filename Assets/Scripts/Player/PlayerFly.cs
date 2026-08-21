using Physics;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Movement
{
    public class PlayerFly : MonoBehaviour
    {
        private void Start()
        {
            PlayerInput.Instance.inp.Player.Fly.started += OnFly;
            PlayerInput.Instance.inp.Player.Fly.canceled += OnFly;
        }

        private void OnDestroy()
        {
            PlayerInput.Instance.inp.Player.Fly.started -= OnFly;
            PlayerInput.Instance.inp.Player.Fly.canceled -= OnFly;
        }

        private void OnFly(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                PlayerPhysicsGravity.Instance.zeroGravity = true;

                PlayerPhysicsForces.Instance.ZeroVerticalImpulses();
            }
            else if (context.canceled)
            {
                PlayerPhysicsGravity.Instance.zeroGravity = false;
            }
        }
    }
}
