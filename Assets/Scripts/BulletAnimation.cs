using System.Collections;
using UnityEngine;

public class BulletAnimation : MonoBehaviour
{
    public Sprite[] bulletSprites;
    private int index = 0;
    private SpriteRenderer mySpriteRenderer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mySpriteRenderer = GetComponent<SpriteRenderer>();
        // guard: solo iniciar si hay sprite renderer y sprites configurados
        if (mySpriteRenderer != null && bulletSprites != null && bulletSprites.Length > 0)
            StartCoroutine(AnimateBullet());
        else
            Debug.LogWarning("BulletAnimation: falta SpriteRenderer o bulletSprites vacío.", this);
    }

    IEnumerator AnimateBullet()
    {
        // bucle continuo en lugar de reiniciar la corutina recursivamente
        while (true)
        {
            yield return new WaitForSeconds(0.2f);
            if (mySpriteRenderer == null || bulletSprites == null || bulletSprites.Length == 0)
                yield break;

            mySpriteRenderer.sprite = bulletSprites[index];
            index++;
            if (index >= bulletSprites.Length)
            {
                index = 0;
            }
        }
    }
}