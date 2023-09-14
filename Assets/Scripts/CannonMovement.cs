using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CannonMovement : AbstractMovement
{

    [SerializeField]
    private PlayerController playerController;

    [field: SerializeField]
    public float DownAngleLimit { get; set; } = 90;
    [field: SerializeField]
    public float UpAngleLimit { get; set; } = 90;
    [field: SerializeField] public CannonControl cannon { get; set; }


    [field: SerializeField]
    public float MoveSensitivity { get; private set; }


    public override void Initialize()
    {
        playerController.Rigidbody.isKinematic = true;
        playerController.Rigidbody.detectCollisions = false;
        playerController.CharacterController.enabled = false;

        transform.eulerAngles = new Vector3(cannon.cylinder.eulerAngles.x - 270, cannon.stand.eulerAngles.y, 0);
        transform.position = cannon.cylinder.transform.position;
        playerController.Camera.localRotation = Quaternion.Euler(-90, 0, 0);
        playerController.popUpController.InCannon();
    }

    public override void Interact()
    {
        playerController.postWwiseEvent.Stop("Play_turn");
        transform.position += Vector3.left * 2;
        playerController.SwitchMode(PlayerController.Mode.Ground);
        playerController.popUpController.HideAll();
    }

    uint framesNotTurnedByLook = 0;
    bool turnedByMove = false;

    bool isTurning()
    {
        return framesNotTurnedByLook < 5 || turnedByMove;
    }

    public override void Look(Vector2 lookInput)
    {
        if (lookInput.sqrMagnitude < float.Epsilon)
        {
            framesNotTurnedByLook++;
            // print("Not looking");
            if (!isTurning())
            {
                playerController.postWwiseEvent.Stop("Play_turn");
            }
            return;
        }

        framesNotTurnedByLook = 0;
        playerController.postWwiseEvent.PlayIfNotPlaying("Play_turn");

        // right-left
        transform.Rotate(Vector3.up * (lookInput.x * Time.deltaTime), Space.World);

        // up-down
        var xDelta = -lookInput.y * Time.deltaTime;
        var newXRot = transform.localRotation.eulerAngles.x + xDelta;
        if (newXRot > DownAngleLimit)
        {
            newXRot = DownAngleLimit;
        }
        else if (newXRot < UpAngleLimit)
        {
            newXRot = UpAngleLimit;
        }
        transform.localRotation = Quaternion.Euler(newXRot, transform.localRotation.eulerAngles.y, 0);

        //transform.Rotate(Vector3.right * xDelta);// Quaternion.Euler(newXRot, 0, 0);
        //if(transform.rotation.eulerAngles.x > UpAngleLimit) {
        //    transform.rotation
        //}

        cannon.RotateVec(playerController.Camera.forward);
    }

    public override void Move(Vector2 moveInput, bool jumpInput)
    {
        moveInput *= MoveSensitivity;

        if (jumpInput)
        {
            playerController.postWwiseEvent.Stop("Play_turn");
            playerController.postWwiseEvent.PlayOverride("Play_cannonShot");
            cannon.Fire(playerController);
        }


        if (moveInput.sqrMagnitude < float.Epsilon)
        {
            turnedByMove = false;
            if (!isTurning())
            {
                playerController.postWwiseEvent.Stop("Play_turn");
            }
            return;
        }

        turnedByMove = true;

        playerController.postWwiseEvent.PlayIfNotPlaying("Play_turn");

        // right-left
        transform.Rotate(Vector3.up * (moveInput.x * Time.deltaTime), Space.World);

        // up-down
        var xDelta = -moveInput.y * Time.deltaTime;
        var newXRot = transform.localRotation.eulerAngles.x + xDelta;
        if (newXRot > DownAngleLimit)
        {
            newXRot = DownAngleLimit;
        }
        else if (newXRot < UpAngleLimit)
        {
            newXRot = UpAngleLimit;
        }
        transform.localRotation = Quaternion.Euler(newXRot, transform.localRotation.eulerAngles.y, 0);

        //transform.Rotate(Vector3.right * xDelta);// Quaternion.Euler(newXRot, 0, 0);
        //if(transform.rotation.eulerAngles.x > UpAngleLimit) {
        //    transform.rotation
        //}

        cannon.RotateVec(playerController.Camera.forward);

        return;
    }

    public override void CustomUpdate()
    {

    }

}
