
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameFeedbackUI : MonoBehaviour
{
    [Header("UI Images")]
    public GameObject caughtImage;
    public GameObject endingImage;

    [Header("Timing")]
    public float caughtDuration = 2f;
    public float endingDuration = 5f;

    [Header("Main Menu")]
    public string mainMenuScene = "MainMenu";

    private Coroutine caughtRoutine;
    private bool endingShown;

    private void Awake()
    {
        caughtImage.SetActive(false);
        endingImage.SetActive(false);
    }

    public void ShowCaught()
    {
        if (endingShown)
            return;

        if (caughtRoutine != null)
            StopCoroutine(caughtRoutine);

        caughtRoutine = StartCoroutine(CaughtSequence());
    }

    private IEnumerator CaughtSequence()
    {
        caughtImage.SetActive(true);

        yield return new WaitForSecondsRealtime(
            caughtDuration);

        caughtImage.SetActive(false);
        caughtRoutine = null;
    }

    public void ShowEnding()
    {
        if (endingShown)
            return;

        endingShown = true;

        if (caughtRoutine != null)
            StopCoroutine(caughtRoutine);

        caughtImage.SetActive(false);

        StartCoroutine(EndingSequence());
    }

    private IEnumerator EndingSequence()
    {
        endingImage.SetActive(true);

        Time.timeScale = 0f;

        yield return new WaitForSecondsRealtime(
            endingDuration);

        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SceneManager.LoadScene(mainMenuScene);
    }
}
