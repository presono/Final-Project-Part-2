using UnityEngine;
using UnityEngine.Events;

public class GameEventListener : MonoBehaviour
{
    [SerializeField] private GameEvent gameEvent;
    [SerializeField] private UnityEvent response;

    // subscribe when active
    private void OnEnable()
    {
        if (gameEvent != null)
            gameEvent.Raised += OnEventRaised;
    }

    // unsubscribe when inactive
    private void OnDisable()
    {
        if (gameEvent != null)
            gameEvent.Raised -= OnEventRaised;
    }

    // inspector unity event 
    private void OnEventRaised()
    {
        response?.Invoke();
    }
}