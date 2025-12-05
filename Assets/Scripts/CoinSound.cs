using UnityEngine;

public class CoinSound : MonoBehaviour
{
    public AudioClip sonidoMoneda;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            AudioSource.PlayClipAtPoint(sonidoMoneda, transform.position, 1f);
            Destroy(gameObject);
        }
    }
}
