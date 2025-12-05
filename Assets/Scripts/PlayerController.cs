using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public float playerJumpForce = 20f;
    public float playerSpeed = 5f;
    public Sprite[] mySprites;
    private int index = 0;
    private Rigidbody2D myrigidbody2D;
    private SpriteRenderer mySpriteRenderer;
    public GameObject Bullet; 
    public GameManager myGameManager;

    
    void Start()
    {
        myrigidbody2D = GetComponent<Rigidbody2D>();
        mySpriteRenderer = GetComponent<SpriteRenderer>();

        StartCoroutine(WalkCoRutine());
        myGameManager = FindObjectOfType<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            myrigidbody2D.linearVelocity = new Vector2(myrigidbody2D.linearVelocity.x, playerJumpForce);
            GetComponent<PlayerSounds>().SonidoSalto();
        }
        myrigidbody2D.linearVelocity = new Vector2(playerSpeed, myrigidbody2D.linearVelocity.y);
        
        
        if (Input.GetKeyDown(KeyCode.Z))
        {
            if (Bullet != null)
            {
                GameObject b = Instantiate(Bullet, transform.position, Quaternion.identity);
                int dir = transform.localScale.x >= 0f ? 1 : -1;
                BulletComportamiento bc = b.GetComponent<BulletComportamiento>();
                if (bc != null)
                {
                    bc.SetDirection(dir);
                }
                GetComponent<PlayerSounds>().SonidoDisparo();
            }
            else
            {
                Debug.LogWarning("Bullet prefab not assigned on PlayerController.");
            }
        }
    }

    IEnumerator WalkCoRutine()
    {
     
        yield return new WaitForSeconds(0.05f);
        mySpriteRenderer.sprite = mySprites[index];
        index++;
        if (index == 3)
        {
            index = 0;
        }
        StartCoroutine(WalkCoRutine());
    }

    void OnTriggerEnter2D(Collider2D collision) { 
        if (collision.CompareTag("ItemGood")) {
            Destroy(collision.gameObject);
            myGameManager.AddScore();
        }
        else if (collision.CompareTag("Enemy")) {
            Destroy(collision.gameObject);
            PlayerDeath();
        }
        else if (collision.CompareTag("DeathZone")) {
            PlayerDeath();
        }
    }

    public void PlayerDeath() {
        GetComponent<PlayerSounds>().SonidoMuerte();
        SceneManager.LoadScene("DeathScene");
    }
 
}


