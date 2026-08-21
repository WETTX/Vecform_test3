using UnityEngine;

namespace Physics
{
    /// <summary>
    /// хранит, касается ли потолка и обрабатывает удары о потолок
    /// </summary>
    public class PlayerPhysicsCeiling : MonoBehaviour
    {
        private const string PLATFORM_TAG = "Platform";

        public bool isCeiling;

        public static PlayerPhysicsCeiling Instance { get; private set; }

        private void Awake()
        {
            Instance = this;
        }

        private void FixedUpdate()
        {
            if (isCeiling)
            {
                PlayerPhysicsForces.Instance.LimitByUpperVerticalImpulses(0);
            }
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag(PLATFORM_TAG))
            {
                isCeiling = true;
            }
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            if (collision.CompareTag(PLATFORM_TAG))
            {
                isCeiling = false;
            }
        }
    }
}
