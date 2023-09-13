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

    [field: SerializeField, Header("Camera rotation")]
    public float MouseSensityvity { get; private set; }
    [field: SerializeField]
    public float ControllerSensityvity { get; private set; }
    [field: SerializeField]
    public float DefaultDownAngleLimit { get; private set; } = 90;
    public float DownAngleLimit { get; set; }
    [field: SerializeField]
    public float DefaultUpAngleLimit { get; private set; } = 90;
    public float UpAngleLimit { get; set; }

    public void SetDefaultLookLimits()
    {
        SetLookLimits(DefaultDownAngleLimit, DefaultUpAngleLimit);
    }
    public void SetLookLimits(float downAngle, float upAngle)
    {
        DownAngleLimit = downAngle;
        UpAngleLimit = upAngle;
    }
    public Vector3 LookVector
    {
        get => camera.forward;
    }

    [field: SerializeField, Header("Ground Movement")]
    public float WalkingSpeed { get; private set; }
    [field: SerializeField]
    public float JumpForce { get; private set; }
    [field: SerializeField]
    public float GravityAcceleration { get; private set; }

    [field: SerializeField]
    public bool InteractPressed { get; private set; }

    // [field: SerializeField, Header("Gliding")]

    private Vector2 moveInput = Vector2.zero;
    private bool jump;
    Vector3 fallingVelocity; // For gravity

    [SerializeField] private bool lookingAtCannon = false;


    private void Awake()
    {
        SetDefaultLookLimits();
    }

    private void Update()
    {
        lookingAtCannon = isLookingAt("Cannon");
    }

    bool isLookingAt(string tagname)
    {
        RaycastHit hitdata;
        return isLookingAt(tagname, out hitdata);
    }
    bool isLookingAt(string tagname, out RaycastHit hitdata)
    {
        Ray ray = new Ray(camera.transform.position, camera.forward);
        Debug.DrawRay(ray.origin, ray.direction * 10);
        if (Physics.Raycast(ray, out hitdata, 3))
        {
            if (hitdata.transform.CompareTag(tagname))
            {
                return true;
            }
        }
        return false;
        
    }


    public void FixedUpdate()
    {
        Move();
    }

    void Move()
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
            if (newXRot > UpAngleLimit && newXRot < 360 - DownAngleLimit) // clamping
            {
                if (newXRot - UpAngleLimit > 360 - DownAngleLimit - newXRot) // clamp up
                    newXRot = 360 - DownAngleLimit;
                else // clamp down
                    newXRot = UpAngleLimit;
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

    public void InteractAction(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Debug.Log("Interact performed");
            InteractPressed = true; 
        }
    }
}
