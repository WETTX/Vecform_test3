using UnityEngine;
using UnityEngine.InputSystem;
using Physics;

public class PlayerDebug : MonoBehaviour
{
    [SerializeField] private float _kaboomScale = 40;
    [SerializeField] private Vector2 _kaboomVector = Vector2.right;
    [SerializeField] private bool _wind;
    [SerializeField] private float _windScale = 50;
    [SerializeField] private Vector2 _windVector = Vector2.right;

    private void Start()
    {
        PlayerInput.Instance.inp.Player.Kaboom.started += OnKaboom;
    }

    private void OnDestroy()
    {
        PlayerInput.Instance.inp.Player.Kaboom.started -= OnKaboom;
    }

    private void FixedUpdate()
    {
        if (_wind)
        {
            PlayerForces.Instance.ApplyForce(_windScale * _windVector.normalized, FMode.Force);
        }
    }

    private void OnKaboom(InputAction.CallbackContext context)
    {
        PlayerForces.Instance.ApplyForce(_kaboomScale * _kaboomVector.normalized, FMode.Impulse);
    }
}
