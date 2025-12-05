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

    // nuevo: referencia al GameManager para sumar puntos
    private GameManager myGameManager;

    // nuevo: referencia a Rigidbody2D del enemigo
    private Rigidbody2D myRigidbody2D;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // cache the SpriteRenderer on this GameObject
        mySpriteRenderer = GetComponent<SpriteRenderer>();

        // start the animation coroutine
        StartCoroutine(WalkCoroutine());

        // obtener GameManager en escena (si existe)
        myGameManager = FindObjectOfType<GameManager>();

        // asegurar que exista un Rigidbody2D configurado para colisiones fiables
        myRigidbody2D = GetComponent<Rigidbody2D>();
        if (myRigidbody2D == null)
        {
            // si no hay, lo añadimos como kinematic (adecuado si mueves por código)
            myRigidbody2D = gameObject.AddComponent<Rigidbody2D>();
            myRigidbody2D.bodyType = RigidbodyType2D.Kinematic;
        }

        // prevenir rotación indeseada y usar detección continua para evitar tunneling
        myRigidbody2D.freezeRotation = true;
        myRigidbody2D.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        // cambio: collider IS trigger para detectar player y balas
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.isTrigger = false; // cambio de false a true
        }
        else
        {
            Debug.LogWarning("EnemyAnimation: falta Collider2D en " + gameObject.name, this);
        }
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

    // nuevo: si la bala usa Trigger
    void OnTriggerEnter2D(Collider2D other)
    {
        // bala: sumar punto y destruir ambos
        if (other.GetComponent<BulletComportamiento>() != null || other.CompareTag("Bullet"))
        {
            if (myGameManager != null) 
                myGameManager.AddScore();
            GetComponent<EnemySounds>().SonidoMuerte();
            
            Destroy(other.gameObject);
            StartCoroutine(Muerte());
        }
        // player: player muere (no destruir enemigo todavía para que player detecte la colisión)
        else if (other.CompareTag("Player") || other.GetComponent<PlayerController>() != null)
        {
            PlayerController pc = other.GetComponent<PlayerController>();
            if (pc != null)
                pc.PlayerDeath();
        }
    }

    IEnumerator Muerte()
    {
        GetComponent<EnemySounds>().SonidoMuerte();
        yield return new WaitForSeconds(0.25f); // espera a que el sonido empiece
        Destroy(gameObject);
    }

    // para detectar PLAYER (colisión física no-trigger)
    void OnCollisionEnter2D(Collision2D collision)
    {
        // si toca al player por colisión física
        if (collision.collider.CompareTag("Player") || collision.collider.GetComponent<PlayerController>() != null)
        {
            PlayerController pc = collision.collider.GetComponent<PlayerController>();
            if (pc != null)
                pc.PlayerDeath();
        }
        // bala por colisión física
        else if (collision.collider.GetComponent<BulletComportamiento>() != null || collision.collider.CompareTag("Bullet"))
        {
            if (myGameManager != null) myGameManager.AddScore();
            Destroy(collision.gameObject);
            Destroy(gameObject);
        }
    }
}



