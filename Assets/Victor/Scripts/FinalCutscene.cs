
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class FinalCutscene : MonoBehaviour
{
    [Header("Tela Preta")]
    public CanvasGroup blackScreen;
    public float blackFadeDuration = 2f;

    [Header("Painel Final")]
    public CanvasGroup finalPanel;
    public float panelFadeDuration = 1.5f;
    public float victorySoundDelay = 2f;

    [Header("Músicas")]
    public AudioSource backgroundMusic;
    public float musicFadeDuration = 2f;

    [Header("Som")]
    public AudioSource victorySound;

    [Header("Cena Inicial")]
    public string startSceneName = "Start";

    private bool endingStarted;

    void Start()
    {
        blackScreen.alpha = 0f;
        finalPanel.alpha = 0f;

        finalPanel.interactable = false;
        finalPanel.blocksRaycasts = false;
    }

    public void StartEnding()
    {
        if (endingStarted) return;

        endingStarted = true;
        StartCoroutine(PlayEnding());
    }

    IEnumerator PlayEnding()
    {
        // Congela o jogo
        Time.timeScale = 0f;

        // Fade-out da música e fade-in da tela preta simultaneamente
        float time = 0f;
        float initialVolume = backgroundMusic != null
            ? backgroundMusic.volume
            : 0f;

        while (time < Mathf.Max(blackFadeDuration, musicFadeDuration))
        {
            time += Time.unscaledDeltaTime;

            if (blackScreen != null)
                blackScreen.alpha = Mathf.Clamp01(time / blackFadeDuration);

            if (backgroundMusic != null && backgroundMusic.isPlaying)
            {
                float musicProgress = musicFadeDuration > 0f
                    ? Mathf.Clamp01(time / musicFadeDuration)
                    : 1f;

                backgroundMusic.volume = Mathf.Lerp(
                    initialVolume,
                    0f,
                    musicProgress
                );
            }

            yield return null;
        }

        if (blackScreen != null)
            blackScreen.alpha = 1f;

        if (backgroundMusic != null)
        {
            backgroundMusic.volume = 0f;
            backgroundMusic.Stop();
        }

        // Espera antes do som
        yield return new WaitForSecondsRealtime(victorySoundDelay);

        if (victorySound != null)
            victorySound.Play();

        // Fade-in do painel
        time = 0f;

        while (time < panelFadeDuration)
        {
            time += Time.unscaledDeltaTime;
            finalPanel.alpha = Mathf.Clamp01(time / panelFadeDuration);
            yield return null;
        }

        finalPanel.alpha = 1f;

        // Libera interação e mouse
        finalPanel.interactable = true;
        finalPanel.blocksRaycasts = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ReturnToStart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(startSceneName);
    }
}
