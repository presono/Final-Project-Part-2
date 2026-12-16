using TMPro;
using UnityEngine;

public class HUDController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private TextMeshProUGUI promptText;

    // listen events
    [SerializeField] private IntEvent onHealthChanged;
    [SerializeField] private StringEvent onPromptChanged;

    // subscribe to hud events
    private void OnEnable()
    {
        if (onHealthChanged != null) onHealthChanged.Raised += UpdateHealth;
        if (onPromptChanged != null) onPromptChanged.Raised += UpdatePrompt;
    }

    // unsubscribe from hud events
    private void OnDisable()
    {
        if (onHealthChanged != null) onHealthChanged.Raised -= UpdateHealth;
        if (onPromptChanged != null) onPromptChanged.Raised -= UpdatePrompt;
    }

    // update player health display
    private void UpdateHealth(int value)
    {
        if (healthText != null) healthText.text = $"HP: {value}";
    }

    private void UpdatePrompt(string text)
    {
        if (promptText != null) promptText.text = text;
    }
}