using UnityEngine;
using System;
using System.Collections;

public class PlayerLife : MonoBehaviour
{
    private const string DANGER_TAG = "Danger";

    public static PlayerLife Instanse { get; private set; }
    public Action OnPlayerDeath;
    public Action OnPlayerRespawn;

    [SerializeField] private bool _isRespawning = true;
    [SerializeField] private float _respawnTime;

    private bool _isAlive = true;

    private BoxCollider2D col;

    private void Awake()
    {
        Instanse = this;

        col = GetComponent<BoxCollider2D>();
    }

    private void Start()
    {
        OnPlayerDeath += Death;
        OnPlayerRespawn += Respawn;
    }

    private void OnDestroy()
    {
        OnPlayerDeath -= Death;
        OnPlayerRespawn -= Respawn;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(DANGER_TAG))
        {
            if (_isAlive)
                OnPlayerDeath?.Invoke();
        }
    }

    private void Death() // мгновенно убивает игрока
    {
        Debug.Log("death");

        _isAlive = false;

        StartCoroutine(RespawnRoutine());
    }

    private IEnumerator RespawnRoutine() // если включен флаг респавна, то вызывает метод респавна через определенное время
    {
        if (_isRespawning)
        {
            yield return new WaitForSeconds(_respawnTime);

            if (!_isAlive)
                OnPlayerRespawn?.Invoke();
        }
    }

    private void Respawn() // мгновенно спавнит (и возрождает) игрока на точке спавна
    {
        Debug.Log("respawn");

        _isAlive = true;
    }
}
