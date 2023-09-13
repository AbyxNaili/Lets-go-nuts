using System.Collections;
using System.Collections.Generic;
using Unity.Properties;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Scripting.APIUpdating;
using static UnityEngine.UI.Image;

public class PlayerController : MonoBehaviour
{
    [field: SerializeField]
    public CharacterController CharacterController { get; private set; }
    [field: SerializeField]
    public Transform Camera { get; private set; }
    [field: SerializeField]
    public PlayerInput PlayerInput { get; private set; }

    [field: SerializeField]
    public float MouseSensitivity { get; private set; }
    [field: SerializeField]
    public float ControllerSensitivity { get; private set; }

    [SerializeField]
    private GroundMovement groundMovement;
    [SerializeField] private CannonMovement cannonMovement;

    [SerializeField]
    private AbstractMovement movement;

    public Vector3 LookVector => Camera.forward;
    public Vector2 MoveInput { get; private set; }
    public Vector2 LookInput { get; private set; }
    public bool JumpPressed { get; private set; }
    public bool InteractPressed { get; private set; }

    [SerializeField] private bool lookingAtCannon = false;
    private void Update()
    {
        groundMovement.Look(LookInput);

        lookingAtCannon = IsLookingAt("Cannon");
    }

    private void Start()
    {
        movement = groundMovement;
    }

    bool IsLookingAt(string tagname)
    {
        RaycastHit hitdata;
        return IsLookingAt(tagname, out hitdata);
    }

    bool IsLookingAt(string tagname, out RaycastHit hitdata)
    {
        Ray ray = new Ray(Camera.position, Camera.forward);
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
        movement.Move(MoveInput, JumpPressed);
        JumpPressed = false;

        if (InteractPressed && lookingAtCannon)
        {
            InteractPressed = false;
            BeACannon();
        }
    }

    void BeACannon()
    {
        CharacterController.enabled = false;
        movement = cannonMovement;
        movement.Init();
    }
    void DontBeACannon()
    {
        CharacterController.enabled = true;
        movement = groundMovement;
        groundMovement.Init();
    }

    public void MoveAction(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            MoveInput = context.ReadValue<Vector2>();
        }
        else if (context.canceled)
        {
            MoveInput = Vector2.zero;
        }
    }

    public void LookAction(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            LookInput = context.ReadValue<Vector2>();

            if (PlayerInput.currentControlScheme == "Keyboard&Mouse")
            {
                LookInput *= new Vector2(1f / Screen.currentResolution.width, 1f / Screen.currentResolution.height);
                LookInput *= MouseSensitivity;
            }
            else if (PlayerInput.currentControlScheme == "Gamepad")
            {
                LookInput *= ControllerSensitivity;
            }
            else
            {
                Debug.LogError("Unrecognized controll scheme: " + PlayerInput.currentControlScheme);
            }
        }
        else if (context.canceled)
        {
            LookInput = Vector2.zero;
        }
    }

    public void JumpAction(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            JumpPressed = true;
        }
    }

    public void InteractAction(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            InteractPressed = true;
        }
    }
}
