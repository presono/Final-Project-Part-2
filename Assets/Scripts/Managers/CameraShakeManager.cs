using UnityEngine;
using Unity.Cinemachine;

[RequireComponent(typeof(CinemachineImpulseSource))]
public class CameraShakeManager : MonoBehaviour
{
    [SerializeField] private CameraShakeEvent shakeEvent;

    private CinemachineImpulseSource impulseSource;

    // cache cinemachine impulse source
    private void Awake()
    {
        impulseSource = GetComponent<CinemachineImpulseSource>();
    }

    // subscribe to shake event
    private void OnEnable()
    {
        if (shakeEvent != null)
            shakeEvent.Raised += TriggerShake;
    }

    // unsub from shake event
    private void OnDisable()
    {
        if (shakeEvent != null)
            shakeEvent.Raised -= TriggerShake;
    }

    // generate cinemachine camera impulse
    public void TriggerShake(float force, Vector3 direction)
    {
        if (impulseSource == null) return;

        Vector3 velocity = direction.sqrMagnitude > 0.001f
            ? direction.normalized * force
            : Vector3.down * force;

        impulseSource.GenerateImpulseWithVelocity(velocity);
    }
}