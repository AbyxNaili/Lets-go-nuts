using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CannonControl : MonoBehaviour
{
    [SerializeField] public Transform cylinder;
    [SerializeField] private Collider cylinderCollider;
    [SerializeField] public Transform stand;
    [SerializeField] public float power;



    public void RotateVec(Vector3 lookVector)
    {
        cylinder.transform.forward = new Vector3(lookVector.x, lookVector.y, lookVector.z);
        stand.transform.forward = new Vector3(lookVector.x, 0, lookVector.z);
    }

    public void Fire(PlayerController projectile)
    {
        print("Fire");
        projectile.SwitchMode(PlayerController.Mode.Flying);
        projectile.flyingMovement.Shoot(cylinder.transform.forward * power);
        StartCoroutine(SwitchColliderCoroutine());
    }

    IEnumerator SwitchColliderCoroutine()
    {
        cylinderCollider.enabled = false;
        yield return new WaitForSeconds(.1f);
        cylinderCollider.enabled = true;
    }

}
