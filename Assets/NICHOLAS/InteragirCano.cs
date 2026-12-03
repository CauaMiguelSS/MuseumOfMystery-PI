
using UnityEngine;

public class InteragirCano : MonoBehaviour
{
    [Header("Raycast")]
    public Camera cameraJogador;
    public float distanciaInteracao = 3f;

    private GirarCano canoAtual;
    private Outline[] outlinesAtuais;

    void Update()
    {
        VerificarCano();

        if (canoAtual != null && Input.GetKeyDown(KeyCode.E))
        {
            canoAtual.Girar();
        }
    }

    void VerificarCano()
    {
        GirarCano novoCano = null;

        Ray ray = cameraJogador.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        if (Physics.Raycast(ray, out RaycastHit hit, distanciaInteracao))
        {
            novoCano = hit.collider.GetComponentInParent<GirarCano>();
        }

        if (novoCano == canoAtual)
            return;

        DesativarOutline();

        canoAtual = novoCano;

        if (canoAtual != null)
        {
            outlinesAtuais = canoAtual.GetComponentsInChildren<Outline>(true);

            foreach (Outline outline in outlinesAtuais)
            {
                outline.enabled = true;
            }
        }
    }

    void DesativarOutline()
    {
        if (outlinesAtuais == null)
            return;

        foreach (Outline outline in outlinesAtuais)
        {
            if (outline != null)
                outline.enabled = false;
        }

        outlinesAtuais = null;
    }

    void OnDisable()
    {
        DesativarOutline();
    }
}

