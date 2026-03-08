using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class Player : MonoBehaviour
{
    Rigidbody2D rigid;
    CapsuleCollider2D capcol;
    Animator anim;
    BGMManager bgmManager;
    public float speed;
    SpriteRenderer spriteRenderer;
    public CameraFollowing camfollow;
    public GameObject gameOverMenu;
    public AudioSource[] playerSounds; // 0 = jump, 1 = boost
    public GameObject clearMenu;
    public GameObject allClearMenu;
    public GameManager gameManager;
    public Sprite[] characterSprite;
    private object playersounds;
    bool isOnhit = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rigid = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        capcol = GetComponent<CapsuleCollider2D>();
        anim = GetComponent<Animator>();

        bgmManager = FindFirstObjectByType<BGMManager>();
    }
    void Start()
    {
        int id = PlayerPrefs.GetInt("PlayerId");
        gameManager.ChangeCharacter(id);
    }
    void FixedUpdate()
    {   
        if(!gameManager.isPausing)
        rigid.linearVelocity = new Vector2(speed,rigid.linearVelocity.y); 
        
    }
    // Update is called once per frame
    void Update()
    {


        if (Input.GetButtonDown("Jump") && !gameManager.isPausing && !isOnhit)
        {
            rigid.AddForceY(gameManager.jumpPower, ForceMode2D.Impulse);
            anim.SetTrigger("isJump");
            playerSounds[0].Play();
        }
        

        
    }

    void OnTriggerEnter2D(Collider2D collision)
    {   
        if (collision.CompareTag("Obstacle"))
        {
            OnHit();
        }

        if (collision.tag == "Finish")
        {
            gameManager.pauseGame();
            if (SceneManager.GetActiveScene().name != "Stage 2")
                clearMenu.SetActive(true);
            else
                allClearMenu.SetActive(true);
        }
        if(collision.tag == "Boost")
        {
            speed = speed + 1;
            playerSounds[1].Play();
            Debug.Log("boost");
        }
    }
    public void OnHit()
    {
        isOnhit = true;
        spriteRenderer.color = new Color(1, 1, 1, 0.5f);
        spriteRenderer.flipY = true;
        capcol.enabled = false;
        rigid.linearVelocity = Vector2.zero;
        rigid.AddForceY(5, ForceMode2D.Impulse);
        camfollow.isfollowing = false;

        gameOverMenu.SetActive(true);
        bgmManager.Mute();
    }

    
}
