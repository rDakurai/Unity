using UnityEngine;

public class PlayerSounds : MonoBehaviour
{
    public AudioSource audioSource;

    [Header("Sonidos del jugador")]
    public AudioClip sonidoSalto;
    public AudioClip sonidoGolpe;
    public AudioClip sonidoDisparo;
    public AudioClip sonidoMuerte;

    public void SonidoSalto()
    {
        audioSource.PlayOneShot(sonidoSalto);
    }

    public void SonidoGolpe()
    {
        audioSource.PlayOneShot(sonidoGolpe);
    }

    public void SonidoDisparo()
    {
        audioSource.PlayOneShot(sonidoDisparo);
    }

    public void SonidoMuerte()
    {
        audioSource.PlayOneShot(sonidoMuerte);
    }
}
