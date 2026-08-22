using System;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.Events;

namespace Physics
{
    /// <summary>
    /// физика гравитации
    /// </summary>
    public class PlayerPhysicsGravity : MonoBehaviour
    {
        private const string PLATFORM_TAG = "Platform";

        public static PlayerPhysicsGravity Instance { get; private set; }

        [SerializeField] private float _gravityScale;
        [SerializeField] private float _gravityAccelerationMultiplier = 1f;
        [SerializeField] private bool _debug = true; // показывать ли то что нужно в дебаге

        public bool zeroGravity;

        private float _currentGravity;
        private float _currentAcceleration => Mathf.Max(0, (_gravityScale * Time.fixedDeltaTime - PlayerPhysicsForces.Instance.Force.y) * _gravityAccelerationMultiplier); // зависит от вертикального воздействия
        private Rigidbody2D rb;

        private void Awake()
        {
            Instance = this;

            rb = GetComponent<Rigidbody2D>();
        }

        private void FixedUpdate()
        {
            UpdateDebug();

            UpdatePhysics();
        }

        private void UpdateDebug()
        {
            if (_debug)
            {
                Debug.Log($"current acc {_currentAcceleration}");
                Debug.Log($"current gravity: {_currentGravity}");
                // Debug.Log($"fall: {IsFalling}");
                Debug.Log($"vel: {rb.linearVelocityY}");
            }
        }

        private void UpdatePhysics() // скорость игрока и гравитация
        {
            // гравитация
            if (zeroGravity)
            {
                _currentGravity = 0;
            }
            else if (PlayerPhysicsGeneral.Instance.IsFalling)
            {
                _currentGravity += _currentAcceleration;
            }
            else
            {
                _currentGravity = _gravityScale;
            }

            PlayerPhysicsForces.Instance.ApplyForce(_currentGravity * Vector2.down, FMode.GravityForce);
        }
    }
}
