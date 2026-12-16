using TMPro;
using UnityEngine;

public class GhostDebugUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI labelText;

    private HunterGhostController hunter;
    private WispGhostController wisp;
    private GhostHealth health;
    private Camera mainCam;

    // cache camera and ghost components
    private void Awake()
    {
        hunter = GetComponentInParent<HunterGhostController>();
        wisp = GetComponentInParent<WispGhostController>();
        health = GetComponentInParent<GhostHealth>();
        mainCam = Camera.main;
    }

    // update billboard rotation and label
    private void LateUpdate()
    {
        if (mainCam != null)
            transform.rotation = Quaternion.LookRotation(transform.position - mainCam.transform.position);

        if (labelText == null) return;

        string stateName = GetCurrentStateName();
        string hpText = health != null ? $"\nHP: {Mathf.CeilToInt(health.CurrentHealth)}/{Mathf.CeilToInt(health.MaxHealth)}" : "";
        labelText.text = $"{stateName}{hpText}";
    }

    // read current state name
    private string GetCurrentStateName()
    {
        if (hunter != null && hunter.StateMachine != null)
            return hunter.StateMachine.CurrentStateName;

        if (wisp != null && wisp.StateMachine != null)
            return wisp.StateMachine.CurrentStateName;

        return "Idle";
    }
}