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
    public PostWwiseEvent postWwiseEvent;

    [SerializeField]
    public GroundMovement groundMovement;
    [SerializeField]
    public CannonMovement cannonMovement;
    [SerializeField]
    public FlyingMovement flyingMovement;
    [SerializeField]
    public GameObject flyingSquirrel;
    [SerializeField]
    public GameObject walkingSquirrel;

    private AbstractMovement movement;

    [SerializeField]
    private int requiredNuts = 5;

    [SerializeField]
    private GameObject victoryUI;

    [SerializeField]
    private GameObject[] victoryObjects;


    public Vector3 LookVector => Camera.forward;
    public Vector2 MoveInput { get; private set; }
    public Vector2 LookInput { get; private set; }
    public bool JumpPressed { get; private set; }
    public bool InteractPressed { get; private set; }

    int mouseInputCounter = 0;

    [SerializeField]
    public PopUpController popUpController;

    public int nuts { get; private set; }

    public bool ControlSchemeIsKeyboard => PlayerInput.currentControlScheme == "Keyboard&Mouse";

    private void Awake()
    {
        SwitchMode(Mode.Ground);
    }


    private void Update()
    {
        movement.Look(LookInput);
        movement.CustomUpdate();

        if (InteractPressed)
        {
            movement.Interact();
        }
        InteractPressed = false;
    }

    public bool IsLookingAt(string tagname)
    {
        RaycastHit hitdata;
        return IsLookingAt(tagname, out hitdata);
    }

    public bool IsLookingAt(string tagname, out RaycastHit hitdata)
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
    }

    public void SwitchMode(Mode mode)
    {
        switch (mode)
        {
            case Mode.Ground:
                movement = groundMovement;
                walkingSquirrel.SetActive(true);
                flyingSquirrel.SetActive(false);
                break;
            case Mode.Cannon:
                movement = cannonMovement;
                flyingSquirrel.SetActive(true);
                walkingSquirrel.SetActive(false);
                break;
            case Mode.Flying:
                movement = flyingMovement;
                flyingSquirrel.SetActive(true);
                walkingSquirrel.SetActive(false);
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
            if (++mouseInputCounter < 10)
            {
                return;
            }

            LookInput = context.ReadValue<Vector2>();

            if (ControlSchemeIsKeyboard)
            {
                LookInput *= new Vector2(1f / Screen.currentResolution.width, 1f / Screen.currentResolution.height);
                LookInput *= MouseSensitivity;
            }
            else
            {
                LookInput *= ControllerSensitivity;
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

    private void AddNut()
    {
        AddNuts(1);
    }

    private bool IsWon(int nuts)
    {
        return nuts >= requiredNuts;
    }

    private void AddNuts(int i)
    {
        nuts += i;
        print("Amount of Nuts: " + nuts);

        if (IsWon(nuts))
        {
            OnVictory();
            print("Victory! You've collected " + nuts + " nuts.");
        }
    }

    void OnVictory()
    {
        victoryUI.SetActive(true);
        victoryObjects[Random.Range(0, victoryObjects.Length)].SetActive(true);
        gameObject.SetActive(false);

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Nut"))
        {
            AddNut();
            other.GetComponentInParent<Nut>().gameObject.SetActive(false);

            postWwiseEvent.PlayOverride("Play_eat");
        }
        else if (other.gameObject.CompareTag("Deadly"))
        {
            print("Deadly");
            CharacterController.enabled = false;
            transform.position = groundMovement.lastSavePosition + Vector3.up * 3;
            SwitchMode(Mode.Ground);
            postWwiseEvent.Stop("Play_wind");
        }
    }

}
