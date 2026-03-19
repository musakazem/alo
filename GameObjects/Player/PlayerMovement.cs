using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float walkSpeed = 5f;
    public float runSpeed = 2f;
    public float walkAcceleration = 0.1f;
    public float stopAcceleration = 0.01f;
    public float gravity = -9.81f;
    public float jumpHeight = 1.5f;

    public float currentSpeed;
    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;
    private float moveX = 0f;
    private float moveZ = 0f;

    void Start()
    {
        controller = GetComponent<CharacterController>();        
    }

    // Update is called once per frame
    void Update()
    {
        isGrounded = controller.isGrounded;

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
        
        float targetX = 0f;
        float targetZ = 0f;
        
        if (Keyboard.current.aKey.isPressed) targetX -= 1f;
        if (Keyboard.current.dKey.isPressed) targetX += 1f;
        if (Keyboard.current.sKey.isPressed) targetZ -= 1f;
        if (Keyboard.current.wKey.isPressed) targetZ += 1f;

        float lerpSpeed = isMoving()? 15f : 5f;
        moveX = Mathf.Lerp(moveX, targetX, Time.deltaTime * lerpSpeed);
        moveZ = Mathf.Lerp(moveZ, targetZ, Time.deltaTime * lerpSpeed);
    
        float currentSpeed = getPlayerSpeed(isGrounded);

        Vector3 move = transform.right * moveX + transform.forward * moveZ;
        
        if (move.magnitude > 1)
        {
            move = move.normalized;
        }

        controller.Move(move * currentSpeed * Time.deltaTime);

        if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        if (currentSpeed > 0)
        {
            Debug.Log($"moveX: {moveX}; moveZ: {moveZ}; speed: {currentSpeed}; move: {move}; magnitude: {move.magnitude}");
        }
    }

    float getPlayerSpeed(bool isGrounded)
    {
        float targetSpeed;

        if (Keyboard.current.leftShiftKey.isPressed && isGrounded)
        {
            targetSpeed = runSpeed;
        } else if (isMoving())
        {
            targetSpeed = walkSpeed;
        } else
        {
            targetSpeed = 0;
        }

        float lerpSpeed  = isMoving() ? walkAcceleration : stopAcceleration;
        currentSpeed = Mathf.Lerp(currentSpeed, targetSpeed, Time.deltaTime * lerpSpeed);
        return currentSpeed;
    }

    bool isMoving()
    {
        return Keyboard.current.wKey.isPressed ||
            Keyboard.current.sKey.isPressed ||
            Keyboard.current.dKey.isPressed ||
            Keyboard.current.aKey.isPressed;
    }
}
