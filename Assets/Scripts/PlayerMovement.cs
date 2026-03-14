using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private CharacterController controller;

    public float speed = 12f;
    public float gravity = -9.81f * 2f; 
    public float jumpHeight = 3f;

    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundMask;

    Vector3 velocity;
    
    // PERBAIKAN: Deklarasikan lastPosition di sini
    Vector3 lastPosition; 

    bool isGrounded;
    bool isMoving;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        // Set posisi awal
        lastPosition = transform.position; 
    }

    void Update()
    {
        // Ground Check
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        if (isGrounded && velocity.y < 0)
        {
            // Agar tetap menempel di tanah
            velocity.y = -2f;
        }

        // Mendapatkan input keyboard (WASD / Panah)
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        // Membuat arah pergerakan
        Vector3 move = transform.right * x + transform.forward * z;

        // Eksekusi pergerakan
        controller.Move(move * speed * Time.deltaTime);

        // Cek apakah bisa melompat
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            // Eksekusi melompat
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // Aplikasikan gravitasi
        velocity.y += gravity * Time.deltaTime;

        // Eksekusi pergerakan vertikal (jatuh/lompat)
        controller.Move(velocity * Time.deltaTime);

        // Cek apakah player sedang bergerak atau diam
        if (lastPosition != transform.position && isGrounded == true)
        {
            isMoving = true;
        }
        else
        {
            isMoving = false;
        }

        // Update posisi terakhir
        lastPosition = transform.position;
    }
}
