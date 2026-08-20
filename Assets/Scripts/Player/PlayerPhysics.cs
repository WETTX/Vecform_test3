using System;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.Events;

namespace Physics
{
    public class PlayerPhysics : MonoBehaviour
    {
        private const string PLATFORM_TAG = "Platform";

        public static PlayerPhysics Instance { get; private set; }

        [SerializeField] private float _gravityScale;
        [SerializeField] private float _gravityAccelerationMultiplier = 1f;

        [Header("Rays")] // IsGrounded и IsCeiling
        [SerializeField] private float _offsetFromCollider = 0.01f;
        [SerializeField] private float _raysLength = 0.005f;
        [SerializeField] private bool _debug = true; // показывать ли то что нужно в дебаге

        public bool zeroGravity;

        private float _currentGravity;
        private float _currentAcceleration => (_gravityScale * Time.fixedDeltaTime - PlayerForces.Instance.Force.y) * _gravityAccelerationMultiplier; // зависит от вертикального воздействия

        private BoxCollider2D col;
        private Rigidbody2D rb;

        public bool IsFalling => rb.linearVelocityY < -0.1f;

        public Action OnJustBeginFalling; // в прошлом шаге симуляции был на земле, а в этом нет

        private void Awake()
        {
            Instance = this;

            rb = GetComponent<Rigidbody2D>();
            col = GetComponent<BoxCollider2D>();
        }

        private void FixedUpdate()
        {
            UpdateDebug();

            UpdatePhysics();
        }

        public bool IsGrounded()
        {
            RaycastHit2D hit1 = Physics2D.Raycast(new Vector3(col.bounds.min.x, col.bounds.min.y - _offsetFromCollider, col.bounds.min.z), Vector2.down, _raysLength);
            RaycastHit2D hit2 = Physics2D.Raycast(new Vector3(col.bounds.min.x + col.size.x * 0.25f, col.bounds.min.y - _offsetFromCollider, col.bounds.min.z), Vector2.down, _raysLength);
            RaycastHit2D hit3 = Physics2D.Raycast(new Vector3(col.bounds.min.x + col.size.x * 0.5f, col.bounds.min.y - _offsetFromCollider, col.bounds.min.z), Vector2.down, _raysLength);
            RaycastHit2D hit4 = Physics2D.Raycast(new Vector3(col.bounds.min.x + col.size.x * 0.75f, col.bounds.min.y - _offsetFromCollider, col.bounds.min.z), Vector2.down, _raysLength);
            RaycastHit2D hit5 = Physics2D.Raycast(new Vector3(col.bounds.min.x + col.size.x, col.bounds.min.y - _offsetFromCollider, col.bounds.min.z), Vector2.down, _raysLength);

            bool isGrounded = false;

            if (hit1.collider != null && hit1.collider.gameObject.CompareTag(PLATFORM_TAG))
            {
                isGrounded = true;
            }
            else if (hit2.collider != null && hit2.collider.gameObject.CompareTag(PLATFORM_TAG))
            {
                isGrounded = true;
            }
            else if (hit3.collider != null && hit3.collider.gameObject.CompareTag(PLATFORM_TAG))
            {
                isGrounded = true;
            }
            else if (hit4.collider != null && hit4.collider.gameObject.CompareTag(PLATFORM_TAG))
            {
                isGrounded = true;
            }
            else if (hit5.collider != null && hit5.collider.gameObject.CompareTag(PLATFORM_TAG))
            {
                isGrounded = true;
            }

            return isGrounded;
        }

        public bool IsCeiling()
        {
            RaycastHit2D hit1 = Physics2D.Raycast(new Vector3(col.bounds.max.x, col.bounds.max.y + 0.01f, col.bounds.min.z), Vector2.up, 0.01f);
            RaycastHit2D hit2 = Physics2D.Raycast(new Vector3(col.bounds.max.x - col.size.x * 0.25f, col.bounds.max.y + 0.01f, col.bounds.min.z), Vector2.up, 0.01f);
            RaycastHit2D hit3 = Physics2D.Raycast(new Vector3(col.bounds.max.x - col.size.x * 0.5f, col.bounds.max.y + 0.01f, col.bounds.min.z), Vector2.up, 0.01f);
            RaycastHit2D hit4 = Physics2D.Raycast(new Vector3(col.bounds.max.x - col.size.x * 0.75f, col.bounds.max.y + 0.01f, col.bounds.min.z), Vector2.up, 0.01f);
            RaycastHit2D hit5 = Physics2D.Raycast(new Vector3(col.bounds.max.x - col.size.x, col.bounds.max.y + 0.01f, col.bounds.min.z), Vector2.up, 0.01f);

            bool isCeiling = false;

            if (hit1.collider != null && hit1.collider.gameObject.CompareTag(PLATFORM_TAG))
            {
                isCeiling = true;
            }
            else if (hit2.collider != null && hit2.collider.gameObject.CompareTag(PLATFORM_TAG))
            {
                isCeiling = true;
            }
            else if (hit3.collider != null && hit3.collider.gameObject.CompareTag(PLATFORM_TAG))
            {
                isCeiling = true;
            }
            else if (hit4.collider != null && hit4.collider.gameObject.CompareTag(PLATFORM_TAG))
            {
                isCeiling = true;
            }
            else if (hit5.collider != null && hit5.collider.gameObject.CompareTag(PLATFORM_TAG))
            {
                isCeiling = true;
            }

            return isCeiling;
        }

        private void UpdateDebug()
        {
            if (_debug)
            {
                Debug.DrawRay(new Vector3(col.bounds.min.x, col.bounds.min.y - _offsetFromCollider, col.bounds.min.z), Vector2.down * _raysLength, Color.red);
                Debug.DrawRay(new Vector3(col.bounds.min.x + col.size.x * 0.25f, col.bounds.min.y - _offsetFromCollider, col.bounds.min.z), Vector2.down * _raysLength, Color.red);
                Debug.DrawRay(new Vector3(col.bounds.min.x + col.size.x * 0.5f, col.bounds.min.y - _offsetFromCollider, col.bounds.min.z), Vector2.down * _raysLength, Color.red);
                Debug.DrawRay(new Vector3(col.bounds.min.x + col.size.x * 0.75f, col.bounds.min.y - _offsetFromCollider, col.bounds.min.z), Vector2.down * _raysLength, Color.red);
                Debug.DrawRay(new Vector3(col.bounds.min.x + col.size.x, col.bounds.min.y - _offsetFromCollider, col.bounds.min.z), Vector2.down * _raysLength, Color.red);

                Debug.DrawRay(new Vector3(col.bounds.max.x, col.bounds.max.y + _offsetFromCollider, col.bounds.min.z), Vector2.up * _raysLength, Color.red);
                Debug.DrawRay(new Vector3(col.bounds.max.x - col.size.x * 0.25f, col.bounds.max.y + _offsetFromCollider, col.bounds.min.z), Vector2.up * _raysLength, Color.red);
                Debug.DrawRay(new Vector3(col.bounds.max.x - col.size.x * 0.5f, col.bounds.max.y + _offsetFromCollider, col.bounds.min.z), Vector2.up * _raysLength, Color.red);
                Debug.DrawRay(new Vector3(col.bounds.max.x - col.size.x * 0.75f, col.bounds.max.y + _offsetFromCollider, col.bounds.min.z), Vector2.up * _raysLength, Color.red);
                Debug.DrawRay(new Vector3(col.bounds.max.x - col.size.x, col.bounds.max.y + _offsetFromCollider, col.bounds.min.z), Vector2.up * _raysLength, Color.red);


                Debug.Log($"current acc {_currentAcceleration}");
                Debug.Log($"current gravity: {_currentGravity}");
            }
        }

        private void UpdatePhysics() // скорость игрока и гравитация
        {
            // гравитация
            if (zeroGravity)
            {
                _currentGravity = 0;
            }
            else if (IsFalling)
            {
                _currentGravity += _currentAcceleration;
            }
            else
            {
                _currentGravity = _gravityScale;
            }

            PlayerForces.Instance.ApplyForce(_currentGravity * Vector2.down, FMode.GravityForce);

            // Debug.Log(PlayerForces.Instance.totalForce);

            // применение сил
            rb.linearVelocity = PlayerForces.Instance.totalForce * 10; // * 10 чтобы не вводить большие числа

            // if (Mathf.Abs(rb.linearVelocityX) < 0.01f)
            // {
            //     rb.linearVelocityX = 0;
            // }

            // if (Mathf.Abs(rb.linearVelocityY) < 0.01f)
            // {
            //     rb.linearVelocityY = 0;
            // }

            // затухание
            PlayerForces.Instance.DecayImpulses();

            // обнуление чтобы не накапливалось
            PlayerForces.Instance.ZeroForces();
        }
    }
}
