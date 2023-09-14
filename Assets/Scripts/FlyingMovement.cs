using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class FlyingMovement : AbstractMovement
{
    [SerializeField]
    PlayerController playerController;
    [SerializeField]
    float glideSpeedForward;
    [SerializeField]
    float glideSpeedDown;
    [SerializeField]
    float speedBlend;
    [SerializeField]
    float turnForce;
    [SerializeField]
    float cameraSpeed;
    [SerializeField]
    float cameraLookMultiplierMouse;
    [SerializeField]
    float cameraLookMultiplierController;
    [SerializeField]
    float maxCameraRotation;

    Vector2 mouseCameraOffset;

    public bool IsGliding
    {
        get => !playerController.Rigidbody.useGravity;
        set
        {
            if (value)
                playerController.popUpController.Fall();
            else
                playerController.popUpController.Glide();
            playerController.Rigidbody.useGravity = !value;
            playerController.postWwiseEvent.ShouldPlay("Play_wind", !value);
        }
    }

    public override void Initialize()
    {
        playerController.Rigidbody.isKinematic = false;
        playerController.Rigidbody.detectCollisions = true;
        playerController.CharacterController.enabled = false;

        IsGliding = false;
        mouseCameraOffset = Vector2.zero;
        playerController.postWwiseEvent.PlayOverride("Play_wind");
    }

    public void Shoot(Vector3 impulse)
    {
        if (!IsGliding)
        {
            playerController.Rigidbody.AddForce(impulse, ForceMode.Impulse);
            Debug.Log(impulse);
        }
    }

    public override void Move(Vector2 moveInput, bool jumpInput)
    {
        if (jumpInput)
        {
            IsGliding = !IsGliding;

            if (IsGliding)
            {
                playerController.postWwiseEvent.Stop("Play_wind");
            }
            else
            {
                playerController.postWwiseEvent.PlayOverride("Play_wind");
            }
        }

        if (IsGliding)
        {
            Glide(moveInput);
        }
        else
        {
            Fly(moveInput);
        }
    }

    void Fly(Vector2 moveInput)
    {

    }

    void Glide(Vector2 moveInput)
    {
        float verticalSpeedDelta = -glideSpeedDown - playerController.Rigidbody.velocity.y;
        verticalSpeedDelta *= speedBlend;

        Vector3 horizontalVelocity = playerController.Rigidbody.velocity;
        horizontalVelocity.y = 0;
        float horizontalSpeed = horizontalVelocity.magnitude;
        float horizontalSpeedDelta = glideSpeedForward - horizontalSpeed;
        horizontalSpeedDelta *= speedBlend;

        horizontalVelocity.Normalize();
        if (horizontalVelocity.magnitude == 0)
            horizontalVelocity = transform.forward;
        Vector3 acceleration = new Vector3(horizontalVelocity.x * horizontalSpeedDelta, verticalSpeedDelta, horizontalVelocity.z * horizontalSpeedDelta) * Time.fixedDeltaTime;
        playerController.Rigidbody.AddForce(acceleration, ForceMode.VelocityChange);

        float turn = moveInput.x * turnForce * Time.fixedDeltaTime;
        playerController.Rigidbody.AddForce(transform.right * turn, ForceMode.Acceleration);
    }

    public override void Look(Vector2 lookInput)
    {
        if (playerController.ControlSchemeIsKeyboard)
        {
            mouseCameraOffset += lookInput * cameraLookMultiplierMouse;
        }
        else
        {
            mouseCameraOffset = lookInput * cameraLookMultiplierController;
        }
        mouseCameraOffset.x = Mathf.Clamp(mouseCameraOffset.x, -maxCameraRotation, maxCameraRotation);
        mouseCameraOffset.y = Mathf.Clamp(mouseCameraOffset.y, -maxCameraRotation, maxCameraRotation);

        var targetCameraLocalRotation = Quaternion.LookRotation(Vector3.up + new Vector3(mouseCameraOffset.x, 0, -mouseCameraOffset.y), Vector3.back);
        playerController.Camera.localRotation = Quaternion.SlerpUnclamped(playerController.Camera.localRotation, targetCameraLocalRotation, cameraSpeed * Time.deltaTime);

        var targetBodyRotation = Quaternion.LookRotation(playerController.Rigidbody.velocity, Vector3.up) * Quaternion.Euler(90, 0, 0);
        transform.rotation = Quaternion.SlerpUnclamped(transform.rotation, targetBodyRotation, cameraSpeed * Time.deltaTime);
    }

    public override void Interact()
    {
    }

    private void OnCollisionEnter(Collision collisino)
    {
        playerController.SwitchMode(PlayerController.Mode.Ground);
        playerController.postWwiseEvent.Stop("Play_wind");
    }

    public override void CustomUpdate()
    {

    }
}
