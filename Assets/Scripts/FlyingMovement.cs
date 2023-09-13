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
    float matchGlideAcceleration;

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
        transform.forward = playerController.Rigidbody.velocity;
    }

    void Glide(Vector2 moveInput)
    {
        playerController.Rigidbody.useGravity = false;
    }

    public override void Look(Vector2 lookInput)
    {

    }

    public override void Interact(bool interactInput)
    {
    }
}
