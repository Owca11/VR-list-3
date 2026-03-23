using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpForce = 5f;
    private Rigidbody _rb;

    private Vector3 movement = Vector3.zero;
    private bool isGrounded;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        Debug.Log("Player script started! Console is working!");
    }

    // Update is called once per frame
    void Update()
    {
        float moveX = 0f;
        float moveZ = 0f;

        if (Keyboard.current.aKey.isPressed)
            moveX = -1;

        if (Keyboard.current.dKey.isPressed)
            moveX = 1;

        if (Keyboard.current.wKey.isPressed)
            moveZ = 1;

        if (Keyboard.current.sKey.isPressed)
            moveZ = -1;

        movement = new Vector3(moveX, 0, moveZ);
        movement = movement.normalized;

        // Jump
        if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
        {
            _rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }

    void FixedUpdate()
    {
        _rb.linearVelocity = new Vector3(movement.x * speed, _rb.linearVelocity.y, movement.z * speed);
    }

    void OnCollisionEnter(Collision collision)
    {
        // Check if the object we collided with has the "Ground" tag
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }
}