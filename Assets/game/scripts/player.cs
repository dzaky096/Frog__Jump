using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class player : MonoBehaviour
{
    //pergerakan
    public float moveSpeed = 5f;
    public float jumpForce = 5f;
    public bool balik;
    //deteksi tanah
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;
    private bool isGrounded;
    //komponen internal
    private Rigidbody2D rb;
    private Animator anim;
    //loncat extra
    public int extraJumpValue = 1;
    private int extraJumps;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        extraJumps = extraJumpValue;
    }

    void balikBadan()
    {
        balik = !balik;
        Vector3 karakter = transform.localScale;
        karakter.x *= -1;
        transform.localScale = karakter;
    }

    // Update is called once per frame
    void Update()
    {
        // garak player maju mundur
        float moveInput = Input.GetAxis("Horizontal");
        rb.velocity = new Vector2(moveInput *moveSpeed, rb.velocity.y);

        if (isGrounded)
        {
            extraJumps = extraJumpValue;
        }

        //loncat ganda
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (isGrounded)
            {
                rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            }
            else if(extraJumps > 0)
            {
                rb.velocity = new Vector2(rb.velocity.x, jumpForce);
                extraJumps--;
            }
        }

        // karaktek balik badan
        if (moveInput > 0 && balik)
        {
            balikBadan();
        }

        else if (moveInput < 0 && !balik)
        {
            balikBadan();
        }

        SetAnimation(moveInput);

    }

    //mendektesi tanah
    private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }
    private void SetAnimation(float moveInput)
    {
        // Bagian ini dihapus/diganti semuanya
        if (isGrounded)
        {
            //saat jalan atau diam
            if (moveInput == 0)
            {
                anim.Play("Player_Idle");
            }
            else
            {
                anim.Play("Player_Run");
            }
        }
        else
        {
            // saat lompat atau jatuh
            if (rb.velocity.y > 0.1f)
            {
                if (extraJumps == 0)
                {
                    anim.Play("Player_DoubleJump");
                }
                else
                {
                    anim.Play("Player_Jump");
                }
            }
            else
            {
                anim.Play("Player_Fall");
            }
        }
    }
}
