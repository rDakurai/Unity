using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class EnemyAnimation : MonoBehaviour
{
    public Sprite[] enemySprites;
    private int index = 0;

    // Add this field to cache the SpriteRenderer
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
        if (enemySprites == null || enemySprites.Length == 0 || mySpriteRenderer == null)
            yield break;

        while (true)
        {
            yield return new WaitForSeconds(0.3f);

            // use the defined enemySprites array and cached renderer
            mySpriteRenderer.sprite = enemySprites[index];

            index++;
            if (index >= enemySprites.Length)
            {
                index = 0;
            }
        }
    }

}



