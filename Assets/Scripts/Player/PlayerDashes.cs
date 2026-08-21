using Physics;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Movement
{
    public class PlayerDashes : MonoBehaviour
    {
        [SerializeField] private float DashScale = 20;

        private void Start()
        {
            PlayerInput.Instance.inp.Player.UpDash.started += OnUpDash;
            PlayerInput.Instance.inp.Player.UpDash.canceled += OnUpDash;

            PlayerInput.Instance.inp.Player.DownDash.started += OnDownDash;
            PlayerInput.Instance.inp.Player.DownDash.canceled += OnDownDash;
        }

        private void OnDestroy()
        {
            PlayerInput.Instance.inp.Player.UpDash.started -= OnUpDash;
            PlayerInput.Instance.inp.Player.UpDash.canceled -= OnUpDash;

            PlayerInput.Instance.inp.Player.DownDash.started -= OnDownDash;
            PlayerInput.Instance.inp.Player.DownDash.canceled -= OnDownDash;
        }

        private void OnUpDash(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                PlayerPhysicsForces.Instance.ApplyForce(DashScale * Vector2.up, FMode.Impulse);
            }
        }

        private void OnDownDash(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                PlayerPhysicsForces.Instance.ApplyForce(DashScale * Vector2.down, FMode.Impulse);
            }
        }
    }
}
