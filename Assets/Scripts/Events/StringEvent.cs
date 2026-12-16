using System;
using UnityEngine;

[CreateAssetMenu(fileName = "NewStringEvent", menuName = "Modular Assets/StringEvent")]
public class StringEvent : ScriptableObject
{
    public event Action<string> Raised;

    // broadcast string value
    public void Raise(string value)
    {
        Raised?.Invoke(value);
    }
}