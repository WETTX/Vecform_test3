using UnityEngine;

namespace Physics
{
    /// <summary>
    /// хранит, касается ли земли и обрабатывает удары о землю
    /// </summary>
    public class PlayerPhysicsGround : MonoBehaviour
    {
        private const string PLATFORM_TAG = "Platform";

        public bool isGrounded;

        public static PlayerPhysicsGround Instance { get; private set; }

        private void Awake()
        {
            Instance = this;
        }

        private void FixedUpdate()
        {
            if (isGrounded)
            {
                PlayerPhysicsForces.Instance.LimitByLowerVerticalImpulses(0);
            }
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag(PLATFORM_TAG))
            {
                isGrounded = true;
            }
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            if (collision.CompareTag(PLATFORM_TAG))
            {
                isGrounded = false;
            }
        }
    }
}

