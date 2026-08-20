using UnityEngine;

namespace Physics
{
    /// <summary>
    /// обнуление вертикальных импульсов вверх при касании потолка
    /// </summary>
    public class PlayerHittingCeiling : MonoBehaviour
    {
        private void FixedUpdate()
        {
            if (PlayerPhysics.Instance.IsCeiling())
            {
                PlayerForces.Instance.LimitByUpperVerticalImpulses(0);
            }
        }
    }
}