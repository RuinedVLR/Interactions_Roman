using UnityEngine;
using TMPro;
using System.Collections;

public class UIManager : MonoBehaviour
{
    [SerializeField] bool isDebugEnabled;
    
    [SerializeField] TMP_Text signMessageText;

    [SerializeField] TMP_Text promptMessageText;

    public bool isRainbow;

    [Header("Fade Out")]
    Coroutine fadeCoroutine;
    float messageDuration = 3f;
    float fadeOutTime = 0.5f;

    public void DisplayMessage(string message)
    {
        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        StartCoroutine(DisplayMessageAndFade(message));
    }

    public void DisplayPromptMessage(string message)
    {
        promptMessageText.text = message;
    }

    public void HidePromptMessage()
    {
        promptMessageText.text = "";
    }

    private IEnumerator DisplayMessageAndFade(string message)
    {
        string previousPrompt = promptMessageText.text;
        promptMessageText.text = "";
        signMessageText.text = message;
        signMessageText.alpha = 255;
        
        float elapsedTime = 0f;

        yield return new WaitForSeconds(3f);

        Color originalColor = signMessageText.color;
        
        while (elapsedTime < messageDuration)
        {
            elapsedTime += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsedTime / fadeOutTime);

            signMessageText.alpha = alpha;

            yield return null;
        }

        signMessageText.text = "";
        promptMessageText.text = previousPrompt;
    }
}
