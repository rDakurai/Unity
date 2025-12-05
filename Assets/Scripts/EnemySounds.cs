using UnityEngine;

public class EnemySounds : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip sonidoMuerte;

    public void SonidoMuerte()
    {
        Debug.Log("SONIDO DE MUERTE ACTIVADO!");
        audioSource.PlayOneShot(sonidoMuerte);
    }
}
