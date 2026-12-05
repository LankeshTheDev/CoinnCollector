using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using TMPro;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public TextMeshProUGUI coinText;
    public AudioClip coinSound;
    public AudioSource footStepsSource;
    public GameObject coinBurstPrefab;

    Rigidbody2D rb;
    Vector2 movement;
    private int coinCount = 0;
    public SpriteRenderer playerGFX;
    public AudioSource audioSource;
    public Animator playerAnimator;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Coin"))
        {
            coinCount++;
            coinText.text = "Coins: " + coinCount + "x";
            audioSource.PlayOneShot(coinSound);
            Instantiate(coinBurstPrefab, other.transform.position, Quaternion.identity);
            Destroy(other.gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
        if (movement.x != 0 || movement.y != 0)
        {
            playerAnimator.SetBool("isWalking", true);
            if (!footStepsSource.isPlaying)
            {
                footStepsSource.Play();
            }
        }
        else
        {
            playerAnimator.SetBool("isWalking", false);
            if (footStepsSource.isPlaying)
            {
                footStepsSource.Stop();
            }
        }

        
        if(movement.x < 0)
        {
            playerGFX.flipX = true;
        }
        else if (movement.x > 0)
        {
            playerGFX.flipX = false;
        }

        movement = movement.normalized;
    }

    void FixedUpdate()
    {
        rb.velocity = movement * speed;
    }
}
