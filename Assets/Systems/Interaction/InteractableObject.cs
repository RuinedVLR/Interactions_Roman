using Unity.VisualScripting;
using UnityEngine;

public class InteractableObject : MonoBehaviour, IInteractable
{
    [SerializeField] bool isDebugEnabled;

    [SerializeField] UIManager uiManager;

    [SerializeField] string prompt;

    [Header("Properties")]
    [SerializeField] public bool autoPickUp;
    [SerializeField] bool rainbowEffect;

    void Awake()
    {
        uiManager = ServiceHub.Instance.UIManager;

        if (uiManager == null) Debug.Log("UIManager not found.");
    }

    public void Interact()
    {
        if (isDebugEnabled) Debug.Log($"Interacted with {gameObject.name}");

        if (rainbowEffect) uiManager.isRainbow = true;

        Destroy(gameObject);
    }

    public void Focused()
    {
        if (autoPickUp)
            Interact();

        uiManager.DisplayPromptMessage(prompt);
    }

    public void UnFocused()
    {
        uiManager.HidePromptMessage();
    }
}
