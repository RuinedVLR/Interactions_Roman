using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractionController : MonoBehaviour
{
    [SerializeField] bool isDebugEnabled;

    [SerializeField] GameObject debugCurrentInteractable;

    [SerializeField] float rainbowSpeed;

    private float hue;
    private float sat;
    private float bri;
    private SpriteRenderer meshRenderer;
    

    private UIManager uiManager;

    IInteractable targetInteractable;

    private void Awake()
    {
        uiManager = ServiceHub.Instance.UIManager;
        meshRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    void Update()
    {
        if (uiManager.isRainbow)
        {
            Color.RGBToHSV(meshRenderer.material.color, out hue, out sat, out bri);
            hue += rainbowSpeed / 10000;
            if (hue >= 1)
            {
                hue = 0;
            }
            sat = 1;
            bri = 1;
            meshRenderer.material.color = Color.HSVToRGB(hue, sat, bri);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out IInteractable foundInteractable))
        {
            targetInteractable = foundInteractable;
            debugCurrentInteractable = other.gameObject;
            targetInteractable.Focused();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.TryGetComponent(out IInteractable foundInteractable))
        {
            targetInteractable.UnFocused();
            targetInteractable = null;
            debugCurrentInteractable = null;
        }
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (isDebugEnabled) Debug.Log($"Attempting to interact");

            if (targetInteractable != null)
            {
                targetInteractable.Interact();
            }
        }
    }
}
