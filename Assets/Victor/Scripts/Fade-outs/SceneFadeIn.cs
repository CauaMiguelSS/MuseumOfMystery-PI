
using UnityEngine;
using System.Collections;

public class SceneFadeIn : MonoBehaviour
{
    [Header("Tela Preta")]
    [SerializeField] private CanvasGroup blackScreen;
    [SerializeField] private float fadeTime = 4f;

    [Header("Jogador")]
    [SerializeField] private MonoBehaviour playerMovement;

    IEnumerator Start()
    {
        playerMovement.enabled = false;

        blackScreen.alpha = 1;

        float t = 0;

        while (t < fadeTime)
        {
            t += Time.unscaledDeltaTime;

            float progress = t / fadeTime;

            // Começa devagar e acelera gradualmente
            float smoothProgress = progress * progress;

            blackScreen.alpha = 1 - smoothProgress;

            yield return null;
        }

        blackScreen.alpha = 0;
        playerMovement.enabled = true;
    }
}
