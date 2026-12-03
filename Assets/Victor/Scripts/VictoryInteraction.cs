
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class VictoryInteraction : MonoBehaviour
{
    [Header("Interação")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float distancia = 3f;

    [Header("Fade")]
    [SerializeField] private CanvasGroup blackScreen;
    [SerializeField] private float fadeDuration = 1.5f;

    [Header("Cena Final")]
    [SerializeField] private string CutsceneFinal;

    [Header("Controle do Jogador")]
    [SerializeField] private MonoBehaviour cameraScript;

    private bool venceu = false;

    private void Update()
    {
        if (venceu)
            return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            VerificarInteracao();
        }
    }

    private void VerificarInteracao()
    {
        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        if (Physics.Raycast(ray, out RaycastHit hit, distancia))
        {
            if (hit.transform == transform)
            {
                StartCoroutine(IniciarCutscene());
            }
        }
    }

    private IEnumerator IniciarCutscene()
    {
        venceu = true;

        if (cameraScript != null)
            cameraScript.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        blackScreen.gameObject.SetActive(true);
        blackScreen.alpha = 0f;

        float tempo = 0f;

        while (tempo < fadeDuration)
        {
            tempo += Time.deltaTime;

            blackScreen.alpha = Mathf.Clamp01(tempo / fadeDuration);

            yield return null;
        }

        blackScreen.alpha = 1f;

        SceneManager.LoadScene(CutsceneFinal);
    }
}
