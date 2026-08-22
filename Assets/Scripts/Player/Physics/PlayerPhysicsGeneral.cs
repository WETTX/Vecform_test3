using UnityEngine;

namespace Physics
{
    /// <summary>
    /// всё что не подошло другим классам физики
    /// </summary>
    public class PlayerPhysicsGeneral : MonoBehaviour
    {
        public static PlayerPhysicsGeneral Instance { get; private set; }

        [SerializeField] private bool _debug;

        private Rigidbody2D rb;

        public bool IsFalling => rb.linearVelocityY < -0.1f && !PlayerPhysicsGround.Instance.isGrounded;

        private void Awake()
        {
            Instance = this;

            rb = GetComponent<Rigidbody2D>();
        }

        private void FixedUpdate()
        {
            // UpdateVelocity();
        }

        private void UpdateVelocity()
        {
            if (PlayerPhysicsGround.Instance.isGrounded && rb.linearVelocityY < 0.05f)
            {
                if (_debug)
                {
                    Debug.Log("ZERO");
                }
                rb.linearVelocityY = 0;
            }
        }
    }
}