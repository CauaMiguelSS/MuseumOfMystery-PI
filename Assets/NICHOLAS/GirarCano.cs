
using UnityEngine;

public class GirarCano : MonoBehaviour
{
    [Header("Rotacao")]
    public float velocidadeRotacao = 300f;

    [Header("Som")]
    public AudioSource audioSource;
    public AudioClip somRotacao;

    private bool girando = false;
    private Quaternion rotacaoDestino;

    void Start()
    {
        rotacaoDestino = transform.localRotation;
    }

    public void Girar()
    {
        if (girando) return;

        if (audioSource != null && somRotacao != null)
        {
            audioSource.PlayOneShot(somRotacao);
        }

        rotacaoDestino *= Quaternion.Euler(0f, 0f, 90f);
        girando = true;
    }

    void Update()
    {
        if (girando)
        {
            transform.localRotation = Quaternion.RotateTowards(
                transform.localRotation,
                rotacaoDestino,
                velocidadeRotacao * Time.deltaTime
            );

            if (Quaternion.Angle(transform.localRotation, rotacaoDestino) < 0.1f)
            {
                transform.localRotation = rotacaoDestino;
                girando = false;
            }
        }
    }
}
