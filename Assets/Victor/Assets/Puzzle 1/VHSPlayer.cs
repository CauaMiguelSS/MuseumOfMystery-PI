
using UnityEngine;
using UnityEngine.Video;
using System.Collections;

public class VHSPlayer : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private TVInteraction tvInteraction;

    [Header("Luz da TV")]
    [SerializeField] private GameObject tvLight;

    [Header("Configuração do VHS")]
    [SerializeField] private string vhsID = "VHS";

    [Header("Visual")]
    [SerializeField] private Transform vhsInsertPoint;

    [Header("Dica do Puzzle")]
    [SerializeField] private CanvasGroup hintText;
    [SerializeField] private float hintDelay = 15f;
    [SerializeField] private float hintDuration = 20f;
    [SerializeField] private float fadeDuration = 1f;

    private bool hasVHS;

    private void Start()
    {
        if (tvLight != null)
            tvLight.SetActive(false);

        if (tvInteraction != null)
            tvInteraction.SetTVAvailable(false);

        if (videoPlayer != null)
            videoPlayer.Stop();

        if (hintText != null)
        {
            hintText.alpha = 0f;
            hintText.gameObject.SetActive(false);
        }
    }

    public bool TryInsertVHS(ItemPickup item)
    {
        if (item == null)
            return false;

        if (item.itemID != vhsID)
            return false;

        if (hasVHS)
            return false;

        hasVHS = true;

        if (vhsInsertPoint != null)
        {
            item.transform.SetParent(vhsInsertPoint);
            item.transform.localPosition = Vector3.zero;
            item.transform.localRotation = Quaternion.identity;
        }

        item.gameObject.SetActive(false);

        if (videoPlayer != null)
            videoPlayer.Play();

        if (tvLight != null)
            tvLight.SetActive(true);

        if (tvInteraction != null)
            tvInteraction.SetTVAvailable(true);

        StartCoroutine(ShowHint());

        return true;
    }

    private IEnumerator ShowHint()
    {
        if (hintText == null)
            yield break;

        yield return new WaitForSeconds(hintDelay);

        hintText.gameObject.SetActive(true);

        yield return StartCoroutine(FadeHint(0f, 1f));

        yield return new WaitForSeconds(hintDuration);

        yield return StartCoroutine(FadeHint(1f, 0f));

        hintText.gameObject.SetActive(false);
    }

    private IEnumerator FadeHint(float start, float end)
    {
        float elapsed = 0f;

        hintText.alpha = start;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            hintText.alpha = Mathf.Lerp(
                start,
                end,
                elapsed / fadeDuration
            );

            yield return null;
        }

        hintText.alpha = end;
    }
}
