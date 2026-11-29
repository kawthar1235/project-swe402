
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class CaptionUI : MonoBehaviour
{
    public static CaptionUI Instance;

    public TMP_Text interactionText;
    public Image captionBackground;

    private Coroutine messageRoutine;
    private string currentMessage;

    private void Awake()
    {
        Instance = this;
        interactionText.text = "";
        captionBackground.enabled = false;
    }

    public void ShowMessage(string message, float duration = 3f)
    {
        if (messageRoutine != null)
            StopCoroutine(messageRoutine);

        currentMessage = message;
        messageRoutine = StartCoroutine(HideAfter(duration));
    }

    private IEnumerator HideAfter(float duration)
    {
        yield return new WaitForSecondsRealtime(duration);

        currentMessage = "";
        interactionText.text = "";
        messageRoutine = null;
    }

    private void LateUpdate()
    {
        if (messageRoutine != null)
        {
            interactionText.text = currentMessage;
            interactionText.enabled = true;
        }

        captionBackground.enabled =
            interactionText.isActiveAndEnabled &&
            !string.IsNullOrWhiteSpace(interactionText.text);
    }
}
