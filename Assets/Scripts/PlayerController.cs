using System.Collections;
using System.Collections.Generic;
using Unity.Properties;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Scripting.APIUpdating;
using static UnityEngine.UI.Image;

public class PlayerController : MonoBehaviour
{
    [SerializeField]
    private CharacterController characterController;
    [SerializeField]
    private new Transform camera;

    [field: SerializeField]
    public float MouseSensityvity { get; private set; }


    [field: SerializeField, Header("Ground Movement")]
    public float WalkingSpeed { get; private set; }

    [field: SerializeField]
    public float JumpForce { get; private set; }

    [field: SerializeField]
    public float GravityAcceleration { get; private set; }

    // [field: SerializeField, Header("Ground Movement")]

    private Vector2 moveInput = Vector2.zero;
    private bool jump;
    Vector3 fallingVelocity; // For gravity

    [SerializeField] private bool lookingAtCannon = false;

    private void Update()
    {


        Ray ray = new Ray(camera.transform.position, camera.forward);
        Debug.DrawRay(ray.origin, ray.direction * 10);
        RaycastHit hitdata;
        if(Physics.Raycast(ray, out hitdata, 3))
        {
            if(hitdata.transform.CompareTag("Cannon"))
            {
                CannonControl cannon = hitdata.transform.gameObject.GetComponent<CannonControl>();
                lookingAtCannon = true;
            }            
        }
        else
        {
            lookingAtCannon = false;
        }
    }

    private void FixedUpdate()
    {
        // move
        Vector3 moveVector = moveInput * WalkingSpeed * Time.fixedDeltaTime;
        characterController.Move(transform.forward * moveVector.y + transform.right * moveVector.x);

        // jump
        if (jump)
        {
            jump = false;
            fallingVelocity.y += JumpForce;
            Debug.Log("jump");
        }

        // gravity
        fallingVelocity.y += -GravityAcceleration * Time.fixedDeltaTime;
        characterController.Move(fallingVelocity * Time.fixedDeltaTime);
        if (fallingVelocity.y < 0 && characterController.collisionFlags == CollisionFlags.Below) // sometimes false when standing on ground!
        {
            // Debug.Log("Gravity cancel");
            fallingVelocity.y = 0;
            // lastGroundedTime = Time.time;
        }
    }

    public void MoveAction(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            moveInput = context.ReadValue<Vector2>();
        }
        else if (context.canceled
        )
        {
            moveInput = Vector2.zero;
        }
    }

    public void LookAction(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Vector2 value = context.ReadValue<Vector2>();

            // right-left
            transform.Rotate(Vector3.up * (value.x * MouseSensityvity * Time.deltaTime), Space.Self);

            // up-down
            var xDelta = -value.y * MouseSensityvity * Time.deltaTime;
            var newXRot = camera.transform.localRotation.eulerAngles.x + xDelta;
            if (newXRot > 90 && newXRot < 270) // clamping (valid values are in range [0;90] || [270;360])
            {
                if (newXRot - 90 > 270 - newXRot) // clamp to up
                    newXRot = 270;
                else // clamp down
                    newXRot = 90;
            }
            camera.localRotation = Quaternion.Euler(newXRot, 0, 0);
        }
    }

    public void JumpAction(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Debug.Log("Jump performed");
            jump = true;
        }
    }
}
