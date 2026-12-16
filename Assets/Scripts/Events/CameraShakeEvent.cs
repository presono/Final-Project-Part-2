using System;
using UnityEngine;

[CreateAssetMenu(fileName = "NewCameraShakeEvent", menuName = "Modular Assets/CameraShakeEvent")]
public class CameraShakeEvent : ScriptableObject
{
    public event Action<float, Vector3> Raised;

    // impulse force and direction
    public void Raise(float force, Vector3 velocityDirection)
    {
        Raised?.Invoke(force, velocityDirection);
    }
}