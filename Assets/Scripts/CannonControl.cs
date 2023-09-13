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

    public void Fire(Transform projectile)
    {
        print("Fire");
        projectile.gameObject.GetComponent<Rigidbody>().AddForce(Vector3.forward * 10);
    }

}
