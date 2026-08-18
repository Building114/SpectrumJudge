using UnityEngine;

namespace SpectrumJudge
{
    internal sealed class VanillaMeterHostProbe : MonoBehaviour
    {
        private scrHitErrorMeter _meter;

        internal void Bind(scrHitErrorMeter meter)
        {
            if (meter != null)
                _meter = meter;
        }

        private void Awake()
        {
            Publish();
        }

        private void OnEnable()
        {
            Publish();
        }

        private void OnDisable()
        {
            Release();
        }

        private void OnDestroy()
        {
            Release();
        }

        private void Publish()
        {
            if (_meter == null)
                _meter = GetComponent<scrHitErrorMeter>();

            if (_meter != null)
                VanillaMeterLifecycleService.ObserveFromProbe(
                    _meter,
                    this);
        }

        private void Release()
        {
            if (_meter == null)
                _meter = GetComponent<scrHitErrorMeter>();

            if (_meter != null)
                VanillaMeterLifecycleService.ReleaseFromProbe(
                    _meter,
                    this);
        }
    }
}
