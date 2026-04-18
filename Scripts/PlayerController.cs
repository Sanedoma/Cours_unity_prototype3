using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Rigidbody playerRB;
    public float jumpForce = 10;
    public float gravityModifier = 2;
    public bool isOnGround = true;
    public bool gameOver;

    private Animator playerAnim;
    public ParticleSystem explosionPartcule;
    public ParticleSystem dirtParticule;
    public AudioClip jumpSound;
    public AudioClip crashSound;
    private AudioSource playerSound;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerRB = GetComponent<Rigidbody>();
        Physics.gravity *= gravityModifier;
        playerAnim = GetComponent<Animator>();
        playerSound = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isOnGround && !gameOver)
        {
            playerRB.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);     
            isOnGround = false;  
            playerAnim.SetTrigger("Jump_trig"); 
            dirtParticule.Stop();
            playerSound.PlayOneShot(jumpSound, 1.0f);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isOnGround = true;
            dirtParticule.Play();

        }else if (collision.gameObject.CompareTag("Obstacle"))
        {
            Debug.Log("Game Over");
            gameOver = true;
            playerAnim.SetBool("Death_b", gameOver);
            playerAnim.SetInteger("DeathType_int", 1);
            explosionPartcule.Play();
            dirtParticule.Stop();
            playerSound.PlayOneShot(crashSound, 1.0f);
        }
    }
}
