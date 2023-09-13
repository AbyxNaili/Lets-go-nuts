using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CannonControl : MonoBehaviour
{
    [SerializeField] public Transform cylinder;
    [SerializeField] public Transform stand;



    public void RotateVec(Vector3 lookVector)
    {
        cylinder.transform.forward = new Vector3(lookVector.x, lookVector.y, lookVector.z);
        stand.transform.forward = new Vector3(lookVector.x, 0, lookVector.z);
    }

    public void Fire(Transform projectile)
    {
        print("Fire");
        //projectile.gameObject.GetComponent<Rigidbody>().AddForce(Vector3.forward * 10);
    }

}
