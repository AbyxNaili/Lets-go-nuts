using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CannonControl : MonoBehaviour
{
    [SerializeField] Transform cylinder;



    public void RotateVec(Vector3 lookVector)
    {
        cylinder.transform.LookAt(lookVector);
    }

    public void Fire()
    {
        print("Fire");
    }

}
