using System;
using UnityEngine;

[CreateAssetMenu(fileName = "NewGameEvent", menuName = "Modular Assets/GameEvent")]
public class GameEvent : ScriptableObject
{
    public event Action Raised;

    // invoke registered listeners
    public void Raise()
    {
        Raised?.Invoke();
    }
}