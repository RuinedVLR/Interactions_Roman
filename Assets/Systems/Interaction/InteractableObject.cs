using Unity.VisualScripting;
using UnityEngine;

public class InteractableObject : MonoBehaviour, IInteractable
{
    [SerializeField] bool isDebugEnabled;

    public void Interact()
    {
        if (isDebugEnabled) Debug.Log($"Interacted with {gameObject.name}");



        Destroy(gameObject);
    }

    public void Focused()
    {

    }

    public void UnFocused()
    {

    }
}
