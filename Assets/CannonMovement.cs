using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CannonMovement : AbstractMovement
{
    [SerializeField] CannonControl cannon;

    [SerializeField]
    private PlayerController playerController;

    [field: SerializeField]
    public float DownAngleLimit { get; set; } = 90;
    [field: SerializeField]
    public float UpAngleLimit { get; set; } = 0;


    public override void Look(Vector2 lookInput)
    {

        // right-left
        transform.Rotate(Vector3.up * (lookInput.x * playerController.MouseSensitivity * Time.deltaTime), Space.World);

        // up-down
        var xDelta = -lookInput.y * playerController.MouseSensitivity * Time.deltaTime;
        var newXRot = transform.localRotation.eulerAngles.x + xDelta;
        if (newXRot > UpAngleLimit && newXRot < 360 - DownAngleLimit) // clamping
        {
            if (newXRot - UpAngleLimit > 360 - DownAngleLimit - newXRot) // clamp up
                newXRot = 360 - DownAngleLimit;
            else // clamp down
                newXRot = UpAngleLimit;
        }
        transform.localRotation = Quaternion.Euler(newXRot, transform.localRotation.eulerAngles.y, transform.localRotation.eulerAngles.z);

        //transform.Rotate(Vector3.right * xDelta);// Quaternion.Euler(newXRot, 0, 0);
        //if(transform.rotation.eulerAngles.x > UpAngleLimit) {
        //    transform.rotation
        //}
        
        cannon.RotateVec(playerController.Camera.forward);
    }

    public override void Move(Vector2 moveInput, bool jumpInput)
    {
        if (jumpInput)
        {
            cannon.Fire(transform);
        }
        return;
    }


    public override void Init()
    {
        transform.position = cannon.transform.position;
        playerController.Camera.localRotation = Quaternion.Euler(-90, 0, 0);
        return;
    }

}
