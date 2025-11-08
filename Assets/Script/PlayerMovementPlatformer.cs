using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovementPlatformer : MonoBehaviour
{
    public float speed; // Kecepatan gerak pemain
    public float jumpForce; // Kekuatan lompatan
    public LayerMask groundLayer; // Layer tanah
    public Transform groundCheck; // Posisi pemeriksaan tanah
    public Transform firePoint; // Referensi ke FirePoint

    private Rigidbody2D rb;
    private bool isGrounded;
    private float moveInput;
    private SpriteRenderer spriteRenderer;
    private Animator animator;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }
   void Update()
    {
        // Mendapatkan input horizontal
        moveInput = Input.GetAxis("Horizontal");

        // Flip karakter saat bergerak kiri atau kanan
        if (moveInput > 0)
        {
            spriteRenderer.flipX = false;
            firePoint.localPosition = new Vector3(0.01f, 0.2f, 0); // Posisi firePoint
            firePoint.localRotation = Quaternion.Euler(0, 0, 0); // Rotasi firePoint

        }
        else if (moveInput < 0)
        {
            spriteRenderer.flipX = true;
            firePoint.localPosition = new Vector3(-0.01f, 0.2f, 0); // Posisi firePoint
            firePoint.localRotation = Quaternion.Euler(0, 120, 0); // Rotasi firePoint

        }

        // Cek apakah karakter berada di tanah
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);

        // Animasi Jump
        animator.SetBool("IsJumping", !isGrounded);
        
        // Melompat jika menekan tombol space dan berada di tanah
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        // Animasi Run
        animator.SetFloat("Speed", Mathf.Abs(moveInput));
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);
    }
}