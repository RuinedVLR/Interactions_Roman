using UnityEngine;

public class InteractableMessage : MonoBehaviour, IInteractable
{
    [SerializeField] UIManager uiManager;

    [Header("Sign Text")]
    [SerializeField] string message;

    [Header("Prompt Message")]
    [SerializeField] string prompt;

    void Awake()
    {
        uiManager = ServiceHub.Instance.UIManager;

        if (uiManager == null) Debug.Log("UIManager not found.");
    }

    public void Interact()
    {
        uiManager.DisplayMessage(message);
    }

    public void Focused()
    {
        uiManager.DisplayPromptMessage(prompt);
    }

    public void UnFocused()
    {
        uiManager.HidePromptMessage();
    }

}
