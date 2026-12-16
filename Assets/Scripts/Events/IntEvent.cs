using System;
using UnityEngine;

[CreateAssetMenu(fileName = "NewIntEvent", menuName = "Modular Assets/IntEvent")]
public class IntEvent : ScriptableObject
{
    public event Action<int> Raised;

    // broadcast int value
    public void Raise(int value)
    {
        Raised?.Invoke(value);
    }
}