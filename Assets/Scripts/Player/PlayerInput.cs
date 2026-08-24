using UnityEngine;
using Movement;


public class PlayerInput : MonoBehaviour
{
    public static PlayerInput Instance { get; private set; }

    public InputSystem inp;

    private void Awake()
    {
        Instance = this;

        inp = new InputSystem();
    }

    private void Start()
    {
        PlayerLife.Instanse.OnPlayerDeath += Death;
        PlayerLife.Instanse.OnPlayerRespawn += Respawn;

        PlayerFly.Instance.OnFlyStarted += DisableJump;
        PlayerFly.Instance.OnFlyCanceled += EnableJump;

    }

    private void OnDestroy()
    {
        PlayerLife.Instanse.OnPlayerDeath -= Death;
        PlayerLife.Instanse.OnPlayerRespawn -= Respawn;

        PlayerFly.Instance.OnFlyStarted += DisableJump;
        PlayerFly.Instance.OnFlyCanceled += EnableJump;
    }

    private void OnEnable()
    {
        inp.Player.Enable();
    }

    private void OnDisable()
    {
        inp.Player.Disable();
    }

    private void Death()
    {
        inp.Player.Disable();
    }

    private void Respawn()
    {
        inp.Player.Enable();
    }

    private void DisableJump()
    {
        inp.Player.Jump.Disable();
    }

    private void EnableJump()
    {
        inp.Player.Jump.Enable();
    }
}
