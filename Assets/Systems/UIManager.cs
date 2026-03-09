using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField] bool isDebugEnabled;
    
    [SerializeField] TMP_Text messageText;

    string currentMessage = "";

    public void Awake()
    {
        currentMessage = "";
    }

    public void DisplayMessage(string message)
    {
        currentMessage = message;

        messageText.text = currentMessage;
    }
}
