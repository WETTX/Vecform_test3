using UnityEngine;
using UnityEngine.InputSystem;
using Physics;

public class PlayerDebug : MonoBehaviour
{
    [SerializeField] private float _kaboomScale = 40;
    [SerializeField] private float _precizeKaboomScale = 40;
    [SerializeField] private Vector2 _allKaboomsVector = Vector2.right;
    [SerializeField] private bool _wind;
    [SerializeField] private float _windScale = 50;
    [SerializeField] private Vector2 _windVector = Vector2.right;
    [SerializeField] private Transform _spawnPoint;

    private void Start()
    {
        PlayerInput.Instance.inp.Player.Kaboom.started += OnKaboom;

        PlayerInput.Instance.inp.Player.Teleport.started += OnTeleport;
    }

    private void OnDestroy()
    {
        PlayerInput.Instance.inp.Player.Kaboom.started -= OnKaboom;

        PlayerInput.Instance.inp.Player.Teleport.started -= OnTeleport;
    }

    private void FixedUpdate()
    {
        UpdateWind();
    }

    private void OnKaboom(InputAction.CallbackContext context)
    {
        PlayerPhysicsForces.Instance.ApplyForce(_kaboomScale * _allKaboomsVector.normalized, FMode.Impulse);
    }

    private void UpdateWind()
    {
        if (_wind)
        {
            PlayerPhysicsForces.Instance.ApplyForce(_windScale * _windVector.normalized, FMode.Force);
        }
    }

    private void OnTeleport(InputAction.CallbackContext context) // телепортирует на точку респавна
    {
        if (_spawnPoint != null)
        {
            transform.position = _spawnPoint.position;
        }
    }
}
