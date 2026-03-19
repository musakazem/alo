using UnityEngine;
using UnityEngine.InputSystem;


public class CameraBob : MonoBehaviour
{
    public float walkBobFrequency = 5f;
    public float runBobFrequency = 10f;
    public float bobAmplitude = 0.05f;

    private float timer = 0f;
    private Vector3 initialLocalPos;

    void Start()
    {
        initialLocalPos = transform.localPosition;    
    }

    void Update()
    {

        bool isMoving = 
            Keyboard.current.wKey.isPressed ||
            Keyboard.current.sKey.isPressed ||
            Keyboard.current.dKey.isPressed ||
            Keyboard.current.aKey.isPressed;

        float currentBobFrequency = getBobFrequency(isMoving);

        if (isMoving)
        {
            timer += Time.deltaTime * currentBobFrequency;

            float bobY = Mathf.Sin(timer) * bobAmplitude;
            float bobX = Mathf.Sin(timer * 0.5f) * bobAmplitude * 0.5f;

            transform.localPosition = initialLocalPos + new Vector3(bobX, bobY, 0f);
        }
        else
        {
            timer = 0f;
            transform.localPosition = Vector3.Lerp(
                transform.localPosition,
                initialLocalPos,
                Time.deltaTime * 10f
            );
        }        
    }

    float getBobFrequency(bool isMoving)
    {
        float bobFrequency = walkBobFrequency;

        if (isMoving && Keyboard.current.leftShiftKey.isPressed)
        {
            bobFrequency = runBobFrequency;
        }

        return bobFrequency;
    }
}
