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

    bool IsGliding = false;

    private Vector3 velocity;

    public override void Initialize()
    {
        playerController.Rigidbody.isKinematic = false;
        playerController.Rigidbody.detectCollisions = true;
        playerController.CharacterController.enabled = false;
    }

    public void SetVelocity(Vector3 velocity)
    {
        if (!IsGliding)
            this.velocity = velocity;
    }

    public override void Move(Vector2 moveInput, bool jumpInput)
    {
        Fly();
    }

    void Fly()
    {
        // gravity
        velocity.y += -playerController.GravityAcceleration * Time.fixedDeltaTime;
        playerController.CharacterController.Move(velocity * Time.fixedDeltaTime);
    }

    void Glide()
    {
        float verticalVelocity = velocity.y;
        Vector3 horizontalVelocity = new Vector3(velocity.x, 0, velocity.z);
        // transform.
    }

    public override void Look(Vector2 lookInput)
    {

    }

    public override void Interact(bool interactInput)
    {
    }
}
