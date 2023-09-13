using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlyingMovement : AbstractMovement
{
    [SerializeField]
    PlayerController playerController;
    [SerializeField]
    float rotationMultiplier;
    [SerializeField]
    float glideSpeedForward;
    [SerializeField]
    float glideSpeedDown;
    [SerializeField]
    float matchGlidespeedRatio;

    public bool IsGliding
    {
        get => !playerController.Rigidbody.useGravity;
        set
        {
            playerController.Rigidbody.useGravity = !value;
        }
    }

    public override void Initialize()
    {
        playerController.Rigidbody.isKinematic = false;
        playerController.Rigidbody.detectCollisions = true;
        playerController.CharacterController.enabled = false;

        IsGliding = false;
        playerController.Camera.localRotation = Quaternion.Euler(-90, 0, 0);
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
            IsGliding = !IsGliding;

        if (IsGliding)
            Glide(moveInput);
        else
            Fly(moveInput);
    }

    void Fly(Vector2 moveInput)
    {

    }

    void Glide(Vector2 moveInput)
    {
        float verticalSpeedTarget = Mathf.Lerp(playerController.Rigidbody.velocity.y, -glideSpeedDown, matchGlidespeedRatio);
        float verticalSpeedDelta = verticalSpeedTarget - playerController.Rigidbody.velocity.y;

        Vector3 horizontalVelocity = playerController.Rigidbody.velocity;
        horizontalVelocity.y = 0;
        float horizontalSpeed = horizontalVelocity.magnitude;
        float horizontalSpeedTarget = Mathf.Lerp(horizontalSpeed, glideSpeedForward, matchGlidespeedRatio);
        float horizontalSpeedDelta = horizontalSpeedTarget - horizontalSpeed;

        horizontalVelocity.Normalize();
        Vector3 acceleration = new Vector3(horizontalVelocity.x, verticalSpeedDelta, horizontalVelocity.z) * Time.fixedDeltaTime;
        playerController.Rigidbody.AddForce(acceleration, ForceMode.VelocityChange);
    }

    public override void Look(Vector2 lookInput)
    {
        transform.forward = playerController.Rigidbody.velocity;
        transform.Rotate(90, 0, 0);
    }

    public override void Interact()
    {
    }
}
