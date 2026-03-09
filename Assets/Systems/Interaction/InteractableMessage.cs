using UnityEngine;

public class InteractableMessage : MonoBehaviour, IInteractable
{
    [SerializeField] UIManager uiManager;

    [SerializeField] string message;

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

    }

    public void UnFocused()
    {

    }

}
