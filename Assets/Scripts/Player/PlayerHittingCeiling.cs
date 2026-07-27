using UnityEngine;

namespace Physics
{
    /// <summary>
    /// обнуление вертикальных импульсов при ударе о потолок
    /// </summary>
    public class PlayerHittingCeiling : MonoBehaviour
    {
        private void FixedUpdate()
        {
            if (PlayerPhysics.Instance.IsCeiling())
            {
                PlayerForces.Instance.ZeroImpulses();
            }
        }
    }
}