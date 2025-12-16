using SDD.Events;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed;
    public float jumpForce;

    private bool isJumping;
    private bool isGrounded;

    public Transform groundCheckLeft;
    public Transform groundCheckRight;

    public Rigidbody2D rb;
    public Animator animator;
    public SpriteRenderer spriteRenderer;

    private Vector3 velocity = Vector3.zero;
    private bool normalGravity = true;

    private Camera mainCamera;
    [SerializeField] private int health;
    [SerializeField] private AudioSource alDead;
    [SerializeField] private AudioSource asDemage;
    [SerializeField] private AudioSource asHealth;

    private void Start()
    {
        mainCamera = GameObject.FindWithTag("MainCamera").GetComponent<Camera>();
    }
    void Update()
    {
        //Gravité
        if (Input.GetKeyDown(KeyCode.G))
        {
            rb.gravityScale *= -1;
            normalGravity = !normalGravity;
        }

        isGrounded = (Mathf.Abs(rb.velocity.y) < 0.1) ? true : false;
        float horizontalMovement = Input.GetAxis("Horizontal") * moveSpeed * Time.deltaTime;

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            isJumping = true;
        }

        MovePlayer(horizontalMovement);

        float characterVelocity = Mathf.Abs(rb.velocity.x);
        animator.SetFloat("Speed", characterVelocity);
    }

    void changeHealth(int i)
    {
        Debug.Log(i);
        health -= i;
        if(i >= 0)
        {
            asDemage.enabled = true;
            Invoke("disableSound", 2f);
        }
        else
        {
            asHealth.enabled = true;
            Invoke("disableSound", 2f);
        }
        EventManager.Instance.Raise(new PlayerHasBeenHitEvent() { life = health });
        if (health <= 0)
        {
            animator.SetBool("Die", true);
            if (i > 0)
            {
                alDead.enabled = true;
                Invoke("kill", 2f);
            }
        }else if(health > 10)
        {
            health = 10;
        }
    }

    void MovePlayer(float _horizontalMovement)
    {
        Vector3 targetVelocity = new Vector2(_horizontalMovement, rb.velocity.y);
        rb.velocity = Vector3.SmoothDamp(rb.velocity, targetVelocity, ref velocity, .05f);

        if(isJumping == true)
        {
            rb.AddForce(new Vector2(0f, jumpForce));
            isJumping = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {

        if (collision.gameObject.CompareTag("Void"))
        {
            changeHealth(health);
            Debug.Log("Void killed");
            return;
        }

        if (collision.gameObject.CompareTag("DEAD"))
        {
            changeHealth(health);
            return;
        }

        if (collision.gameObject.CompareTag("Missile") || collision.gameObject.CompareTag("Obstacle"))
        {
            changeHealth(1);
            Destroy(collision.gameObject);

            if (collision.gameObject.CompareTag("Missile"))
            {
                mainCamera.transform.Translate(Vector3.left * 15f * Time.deltaTime);
            }
        }

        if (collision.gameObject.CompareTag("missile_heart"))
        {
            changeHealth(-10);
            Destroy(collision.gameObject);
        }

        if (collision.gameObject.CompareTag("slime"))
        {
            Debug.Log("slime");
        }
    }

    private void kill()
    {
        SceneManager.LoadScene("Demo1");
    }

    private void disableSound()
    {
        asDemage.enabled = false;
        alDead.enabled = false;
        asHealth.enabled = false;
    }
}
