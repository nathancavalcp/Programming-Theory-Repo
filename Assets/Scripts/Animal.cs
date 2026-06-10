using System.Globalization;
using UnityEngine;
using UnityEngine.InputSystem;

public class Animal : MonoBehaviour
{

    // ENCAPSULATION : properties are implemented into the code
    private float m_MoveSpeed;
    public float MoveSpeed
    {
        get { return m_MoveSpeed; }
        set { m_MoveSpeed = value; }
    }
    private float m_JumpHeight;
    public float JumpHeight
    {
        get { return m_JumpHeight; }
        set { m_JumpHeight = value; }
    }

    private float rotationSpeed = 180.0f;
    private Rigidbody animalRb;
    private Vector2 moveInput;
    private bool isGrounded;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected void Start()
    {
        animalRb = gameObject.GetComponent<Rigidbody>();
        Debug.Log("Animal class loaded");
    }

    // Update is called once per frame
    protected void Update()
    {
        Jump();
    }

    protected void FixedUpdate()
    {
        Move();
    }

    // ABSTRACTION : Movement is now organized in methods (Jump, Move) to ensure a cleaner, readable code.
    protected void Jump()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
        {
            animalRb.AddForce(Vector3.up * JumpHeight, ForceMode.Impulse);
        }
        isGrounded = false;
    }
    protected void Move()
    {
        Vector2 moveInput = Vector2.zero;

        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) moveInput.y = 1.0f;
        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) moveInput.y = -1.0f;

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed && isGrounded) moveInput.x = -1.0f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed && isGrounded) moveInput.x = 1.0f;

        Vector3 movement = transform.forward * moveInput.y * MoveSpeed * Time.fixedDeltaTime;
        animalRb.MovePosition(animalRb.position + movement);

        float turnDirection = moveInput.x;
        if (moveInput.y < 0)
            turnDirection = -turnDirection;

        float turn = turnDirection * rotationSpeed * Time.fixedDeltaTime;
        Quaternion turnRotation = Quaternion.Euler(0f, turn, 0f);
        animalRb.MoveRotation(animalRb.rotation * turnRotation);
    }

    // POLYMORPHISM : This method will change depending on the animal
    protected virtual void EmitSound()
    {
        
    }

    protected void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }
}
