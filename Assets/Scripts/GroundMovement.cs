using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;
using UnityEngine.InputSystem;

public class GroundMovement : AbstractMovement
{
    [SerializeField]
    private PlayerController playerController;

    [field: SerializeField]
    public float WalkingSpeed { get; private set; }
    [field: SerializeField]
    public float JumpForce { get; private set; }
    [field: SerializeField]
    public float DownAngleLimit { get; set; } = 90;
    [field: SerializeField]
    public float UpAngleLimit { get; set; } = 90;
    [field: SerializeField]
    public float JumpBuffer { get; private set; } = .1f;
    [field: SerializeField]
    public float FallTimeToGlide { get; private set; } = 1f;

    Vector3 fallingVelocity;
    float lastGroundedTime;
    public Vector3 lastSavePosition;

    public override void Initialize()
    {
        playerController.Rigidbody.isKinematic = true;
        playerController.Rigidbody.detectCollisions = false;
        playerController.CharacterController.enabled = true;
        playerController.Camera.localRotation = Quaternion.Euler(0, 0, 0);
        transform.localRotation = Quaternion.Euler(0, 0, 0);
        playerController.popUpController.HideAll();
    }

    bool inAir = false;
    [SerializeField]
    float steplength = 2;
    [SerializeField]
    float stepTimer = 0;

    private bool canonPopup = false;
    private bool glidePopup = false;

    public override void Move(Vector2 moveInput, bool jumpInput)
    {
        // move
        Vector3 moveVector = moveInput * WalkingSpeed * Time.fixedDeltaTime;
        playerController.CharacterController.Move(transform.forward * moveVector.y + transform.right * moveVector.x);

        if (glidePopup)
        {
            glidePopup = false;
            playerController.popUpController.HideAll();
        }

        // jump and air time
        float groundedDelta = Time.time - lastGroundedTime;
        if (groundedDelta < JumpBuffer)
        {
            if (jumpInput && !inAir)
            {
                fallingVelocity.y += JumpForce;
                inAir = true;
            }
        }
        else
        {
            inAir = true;

            if (groundedDelta > FallTimeToGlide)
            {
                playerController.popUpController.Glide();
                glidePopup = true;
                if (jumpInput && groundedDelta > FallTimeToGlide)
                {
                    playerController.SwitchMode(PlayerController.Mode.Flying);
                    playerController.flyingMovement.IsGliding = true;
                }
            }
        }

        if (!inAir)
        {
            float speed = moveInput.magnitude;
            if (speed > float.Epsilon)
            {
                stepTimer -= speed * Time.fixedDeltaTime;

                if (stepTimer < 0)
                {
                    playerController.postWwiseEvent.PlayAndForget("Play_steps");
                    stepTimer = steplength;
                }
            }
        }

        // gravity
        fallingVelocity.y += -playerController.GravityAcceleration * Time.fixedDeltaTime;
        playerController.CharacterController.Move(fallingVelocity * Time.fixedDeltaTime);
        if (playerController.CharacterController.collisionFlags == CollisionFlags.Below)
        {
            if (fallingVelocity.y < 0) // sometimes false when standing on ground!
            {
                fallingVelocity.y = 0;

                if (inAir)
                {
                    playerController.postWwiseEvent.PlayOverride("Play_land");
                    print("Landed");
                    inAir = false;
                }
            }

            lastGroundedTime = Time.time;
            lastSavePosition = transform.position;
        }
    }

    public override void Look(Vector2 lookInput)
    {
        // right-left
        transform.Rotate(Vector3.up * (lookInput.x * Time.deltaTime), Space.Self);

        // up-down
        var xDelta = -lookInput.y * Time.deltaTime;
        var newXRot = playerController.Camera.localRotation.eulerAngles.x + xDelta;
        if (newXRot > UpAngleLimit && newXRot < 360 - DownAngleLimit) // clamping
        {
            if (newXRot - UpAngleLimit > 360 - DownAngleLimit - newXRot) // clamp up
                newXRot = 360 - DownAngleLimit;
            else // clamp down
                newXRot = UpAngleLimit;
        }
        playerController.Camera.localRotation = Quaternion.Euler(newXRot, 0, 0);
    }

    public override void CustomUpdate()
    {
        if (playerController.IsLookingAt("Cannon"))
        {
            playerController.popUpController.EnterCannon();
            canonPopup = true;
        }
        else if (canonPopup)
        {
            canonPopup = false;
            playerController.popUpController.HideAll();
        }
    }

    public override void Interact()
    {
        if (playerController.IsLookingAt("Cannon", out RaycastHit hit))
        {
            CannonControl cannon = hit.collider.gameObject.GetComponentInParent<CannonControl>();
            playerController.cannonMovement.cannon = cannon;
            playerController.SwitchMode(PlayerController.Mode.Cannon);
        }
    }
}
