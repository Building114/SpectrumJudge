using UnityEngine;

namespace SpectrumJudge
{
    internal sealed class RuntimeDriver : MonoBehaviour
    {
        private void Update()
        {
            RuntimeFrameCoordinator.Update();
        }

        private void LateUpdate()
        {
            RuntimeFrameCoordinator.LateUpdate();
        }

        private void OnGUI()
        {
            RuntimeFrameCoordinator.DrawOverlay();
        }
    }
}
