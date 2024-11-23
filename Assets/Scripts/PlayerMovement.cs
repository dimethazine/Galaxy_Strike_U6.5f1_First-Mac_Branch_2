// using System.Numerics;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float controlSpeed = 50f;
    [SerializeField] float xClampRange = 30f;
    [SerializeField] float yClampRange = 30f;
    [SerializeField] float controlRollFactor = 20f;
    [SerializeField] float controlPitchFactor = 30f;
    [SerializeField] float rotationSpeed = 5f;

    Vector2 movement;


    void Update()
    {
        ProcessTranslation();
        ProcessRotation();
    }


    public void OnMove(InputValue value)
    {
        movement = value.Get<Vector2>();

    }

    void ProcessTranslation()
    {

        float xOffset = movement.x * controlSpeed * Time.deltaTime;
        float rawXPos = transform.localPosition.x + xOffset;
        float clampedXPos = Mathf.Clamp(rawXPos, -xClampRange, xClampRange);
        float yOffset = movement.y * controlSpeed * Time.deltaTime;
        float rawYPos = transform.localPosition.y + yOffset;
        float clampedYPos = Mathf.Clamp(rawYPos, -yClampRange, yClampRange);
        transform.localPosition = new Vector3(clampedXPos, clampedYPos, 0f);
    }

    void ProcessRotation()
    {
        float roll = -controlRollFactor * movement.x;
        float pitch = -controlPitchFactor * movement.y;
        Quaternion targetRotation = Quaternion.Euler(pitch, 0f, roll);
        transform.localRotation = Quaternion.Lerp(transform.localRotation, targetRotation, rotationSpeed * Time.deltaTime);
    }
    // void ProcessRotation()
    // {
    //     float rotationSpeed = 5f;

    //     // Clamp the target rotation value
    //     float targetXRotated = Mathf.Clamp(movement.x * -30f, -30f, 30f); // Adjust rotation limits as needed

    //     // Calculate the target rotation based on clamped value
    //     Quaternion targetRotation = Quaternion.Euler(0f, 0f, targetXRotated);

    //     // Smoothly interpolate the local rotation towards the target rotation
    //     transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRotation, rotationSpeed * Time.deltaTime);
    // }

}

