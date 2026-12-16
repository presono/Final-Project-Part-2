using System;
using UnityEngine;

[CreateAssetMenu(fileName = "NewVFXEvent", menuName = "Modular Assets/VFXEvent")]
public class VFXEvent : ScriptableObject
{
    public event Action<VFXType, Vector3, Quaternion> Raised;

    // vfx type and transform
    public void Raise(VFXType type, Vector3 position, Quaternion rotation)
    {
        Raised?.Invoke(type, position, rotation);
    }
}