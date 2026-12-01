
using System.Collections;
using UnityEngine;
using TMPro;

public class DialogueManager : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TextMeshProUGUI dialogueText;

    [Header("Configuracoes")]
    [SerializeField] private float tempoPorFala = 3f;
    [SerializeField] private float velocidadeDigitacao = 0.035f;

    public static bool IsPlaying { get; private set; }

    private Coroutine dialogueCoroutine;

    private void Awake()
    {
        dialoguePanel.SetActive(false);
    }

    public void IniciarDialogo(string[] falas, System.Action aoTerminar)
    {
        if (IsPlaying || falas == null || falas.Length == 0)
            return;

        StartCoroutine(ExecutarDialogoComCallback(falas, aoTerminar));
    }

    private IEnumerator ExecutarDialogoComCallback(
        string[] falas,
        System.Action aoTerminar)
    {
        IsPlaying = true;
        dialoguePanel.SetActive(true);

        foreach (string fala in falas)
        {
            if (string.IsNullOrWhiteSpace(fala))
                continue;

            yield return StartCoroutine(DigitarTexto(fala));

            yield return new WaitForSecondsRealtime(tempoPorFala);
        }

        dialoguePanel.SetActive(false);
        IsPlaying = false;

        aoTerminar?.Invoke();
    }

    public void IniciarDialogo(string[] falas)
    {
        if (IsPlaying || falas == null || falas.Length == 0)
            return;

        dialogueCoroutine = StartCoroutine(ExecutarDialogo(falas));
    }

    private IEnumerator ExecutarDialogo(string[] falas)
    {
        IsPlaying = true;
        dialoguePanel.SetActive(true);

        foreach (string fala in falas)
        {
            if (string.IsNullOrWhiteSpace(fala))
                continue;

            yield return StartCoroutine(DigitarTexto(fala));

            yield return new WaitForSecondsRealtime(tempoPorFala);
        }

        dialoguePanel.SetActive(false);

        IsPlaying = false;
        dialogueCoroutine = null;
    }

    private IEnumerator DigitarTexto(string texto)
    {
        dialogueText.text = texto;
        dialogueText.maxVisibleCharacters = 0;

        dialogueText.ForceMeshUpdate();

        int totalCaracteres = dialogueText.textInfo.characterCount;

        for (int i = 0; i <= totalCaracteres; i++)
        {
            dialogueText.maxVisibleCharacters = i;

            yield return new WaitForSecondsRealtime(velocidadeDigitacao);
        }
    }
}
