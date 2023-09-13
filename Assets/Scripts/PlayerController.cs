using System.Collections;
using System.Collections.Generic;
using Unity.Properties;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Scripting.APIUpdating;
using static UnityEngine.UI.Image;

public class PlayerController : MonoBehaviour
{
    public enum Mode
    {
        Ground,
        Cannon,
        Flying,
    }

    [field: SerializeField]
    public CharacterController CharacterController { get; private set; }
    [field: SerializeField]
    public Rigidbody Rigidbody { get; private set; }
    [field: SerializeField]
    public Transform Camera { get; private set; }
    [field: SerializeField]
    public PlayerInput PlayerInput { get; private set; }

    [field: SerializeField]
    public float MouseSensitivity { get; private set; }
    [field: SerializeField]
    public float ControllerSensitivity { get; private set; }
    [field: SerializeField]
    public float GravityAcceleration { get; private set; }


    [SerializeField]
    private GroundMovement groundMovement;
    [SerializeField]
    private CannonMovement cannonMovement;
    [SerializeField]
    public FlyingMovement flyingMovement;

    private AbstractMovement movement;

    public Vector3 LookVector => Camera.forward;
    public Vector2 MoveInput { get; private set; }
    public Vector2 LookInput { get; private set; }
    public bool JumpPressed { get; private set; }
    public bool InteractPressed { get; private set; }

    [SerializeField] private bool lookingAtCannon = false;
    [SerializeField] private GameObject KeyboardPopUp;
    [SerializeField] private GameObject GamepadPopUp;
    private GameObject popUp;

    private void Awake()
    {
        SwitchMode(Mode.Ground);
        popUp = KeyboardPopUp;
    }


    private void Update()
    {
        movement.Look(LookInput);

        lookingAtCannon = IsLookingAt("Cannon");
        if (lookingAtCannon)
        {
            if(!popUp.activeSelf) InteractPopUp();
        }
        else
        {
            if(popUp.activeSelf) popUp.SetActive(false);
        }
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
            SwitchMode(Mode.Cannon);
        }
        InteractPressed = false;
    }

    public void SwitchMode(Mode mode)
    {
        switch (mode)
        {
            case Mode.Ground:
                movement = groundMovement;
                break;
            case Mode.Cannon:
                movement = cannonMovement;
                break;
            case Mode.Flying:
                movement = flyingMovement;
                break;
        }

        movement.Initialize();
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
    
    private void InteractPopUp()
    {
        if (PlayerInput.currentControlScheme == "Keyboard&Mouse")
        {
            popUp = KeyboardPopUp;
        }
        else if (PlayerInput.currentControlScheme == "Gamepad")
        {
            popUp = GamepadPopUp;
        }
        else
        {
            Debug.LogError("Unrecognized controll scheme: " + PlayerInput.currentControlScheme);
        }
        popUp.SetActive(true);
    }
}
