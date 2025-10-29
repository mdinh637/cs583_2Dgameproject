using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    private Rigidbody2D rb; //reference Rigidbody2D component
    private SpriteRenderer sr; //reference SpriteRenderer component
    private bool isGrounded; //check if player is touching the ground
    private bool canMove = true; //check if player can move (used for stun or attack)
    private int extraJumps; //track remaining extra jumps
    private int currentHealth; //current health value
    private Animator animator; //reference Animator component
    private AudioSource audioSource; //audio source for player sound effects
    private bool attacking = false; //check if player is currently attacking

    //movement values
    public float moveSpeed = 5f; //player horizontal speed
    public float jumpForce = 10f; //force applied when jumping
    public int extraJumpsVal = 1; //number of extra jumps allowed
    public float knockbackForce = 3f; //vertical force when taking damage

    //player stats and attack setup
    public int maxHealth = 3; //maximum player health
    public Image healthImg; //UI health bar
    public GameObject attackHitbox; //attack hitbox object
    public float attackDuration = 0.2f; //duration of attack hitbox

    //ground check setup
    public Transform groundCheck; //transform used to detect ground
    public float groundCheckRadius = 0.2f; //radius for ground check circle
    public LayerMask groundLayer; //layer mask for what counts as ground

    //sound effects
    public AudioClip runSound;
    public AudioClip jumpSound;
    public AudioClip hurtSound;
    public AudioClip attackSound;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
        animator = GetComponent<Animator>();
        currentHealth = maxHealth; //initialize health
        extraJumps = extraJumpsVal; //set extra jump count
    }

    void Update()
    {
        //block input if stunned or attacking
        if (!canMove) return;
        if (attacking) return;

        //horizontal movement
        float moveInput = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);

        //flip sprite direction
        if (moveInput > 0)
        {
            transform.localScale = new Vector3(1, 1, 1); //face right
        }
        else if (moveInput < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1); //face left
        }

        //reset jumps when on ground
        if (isGrounded)
        {
            extraJumps = extraJumpsVal;
        }

        //jump input
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W))
        {
            if (isGrounded)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                PlaySound(jumpSound);
            }
            else if (extraJumps > 0)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                PlaySound(jumpSound);
                extraJumps--;
            }
        }

        //attack input
        if (Input.GetMouseButtonDown(0) && !attacking)
        {
            StartCoroutine(Attack());
            PlaySound(attackSound);
        }

        //update animations and health bar
        SetAnimation(moveInput);
        healthImg.fillAmount = (float)currentHealth / maxHealth;
    }

    private void FixedUpdate()
    {
        //ground detection
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    private void SetAnimation(float moveInput)
    {
        if (isGrounded)
        {
            if (moveInput != 0)
            {
                animator.Play("run");

                //play running sound if not already playing
                if (!audioSource.isPlaying || audioSource.clip != runSound)
                {
                    PlaySound(runSound);
                }
            }
            else
            {
                animator.Play("idle");

                //stop running sound if player is idle
                if (audioSource.clip == runSound)
                {
                    audioSource.Stop();
                }
            }
        }
        else
        {
            //handle jump and fall animation
            if (rb.linearVelocity.y > 0)
            {
                animator.Play("jump");
            }
            else
            {
                animator.Play("fall");
            }

            //stop running sound while in air
            if (audioSource.clip == runSound)
            {
                audioSource.Stop();
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        //check for damage from enemies or spikes
        if (collision.gameObject.CompareTag("Damage") || collision.gameObject.CompareTag("Enemy"))
        {
            PlaySound(hurtSound);
            currentHealth -= 1;

            //apply knockback
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce - knockbackForce);

            //apply stun and flash red
            StartCoroutine(DamageCooldown());
            StartCoroutine(HitStun(0.3f));

            //check for death
            if (currentHealth <= 0)
            {
                Dead();
            }
        }
    }

    private IEnumerator DamageCooldown()
    {
        //flash red to show player took damage
        sr.color = Color.red;
        yield return new WaitForSeconds(0.4f);
        sr.color = Color.white;
    }

    private IEnumerator HitStun(float duration)
    {
        //temporarily disable movement
        canMove = false;
        yield return new WaitForSeconds(duration);
        canMove = true;
    }

    private IEnumerator Attack()
    {
        //disable movement and enable attack hitbox
        attacking = true;
        canMove = false;
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        attackHitbox.SetActive(true);
        animator.Play("attack");

        yield return new WaitForSeconds(attackDuration);

        //turn off hitbox and allow movement
        attackHitbox.SetActive(false);
        attacking = false;
        canMove = true;
    }

    public void Dead()
    {
        //reload scene when player dies
        UnityEngine.SceneManagement.SceneManager.LoadScene("GameScene");
    }

    private void PlayLoop(AudioClip clip)
    {
        //play a looping sound (like run)
        audioSource.clip = clip;
        audioSource.loop = true;
        audioSource.Play();
    }

    private void PlaySound(AudioClip audioClip)
    {
        //play one-time sounds (like jump, attack, hurt)
        audioSource.loop = false;
        audioSource.clip = audioClip;
        audioSource.Play();
    }
}


