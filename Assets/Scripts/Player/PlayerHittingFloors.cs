using UnityEngine;

namespace Physics
{
    /// <summary>
    /// обнуление вертикальных импульсов вниз при касании пола
    /// </summary>
    public class PlayerHittingFloors : MonoBehaviour
    {
        private void FixedUpdate()
        {
            if (PlayerPhysics.Instance.IsGrounded())
            {
                PlayerForces.Instance.LimitByLowerVerticalImpulses(0);
            }
        }
    }
}
