using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class StarAnimation : MonoBehaviour
{
    public Sprite[] starSprites;
    private int index = 0;
    private SpriteRenderer mySpriteRenderer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
     void Start()
    {
        // cache the SpriteRenderer on this GameObject
        mySpriteRenderer = GetComponent<SpriteRenderer>();

        // start the animation coroutine
        StartCoroutine(WalkCoroutine());
    }

    IEnumerator WalkCoroutine()
    {
        // guard: nothing to animate
        if (starSprites == null || starSprites.Length == 0 || mySpriteRenderer == null)
            yield break;

        while (true)
        {
            yield return new WaitForSeconds(0.05f);

            // use the defined enemySprites array and cached renderer
            mySpriteRenderer.sprite = starSprites[index];

            index++;
            if (index >= starSprites.Length)
            {
                index = 0;
            }
        }
    }

}
