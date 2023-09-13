using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class AbstractMovement : MonoBehaviour
{
    public abstract void Move(Vector2 moveInput, bool jumpInput);
    public abstract void Look(Vector2 lookInput);
    public abstract void Interact(bool interactInput);
    public abstract void Initialize();
}
