using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CannonControl : MonoBehaviour
{
    [SerializeField] float rotationX;
    [SerializeField] float rotationY;
    [SerializeField] Transform cylinder;


    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        RotateX(rotationX);
        RotateY(rotationY);
    }

    void RotateX(float rotationX)
    {
        print(rotationX);
        transform.Rotate(0, rotationX, 0);
    }
    void RotateY(float rotationY)
    {
        print(rotationY);
        cylinder.Rotate(rotationY, 0, 0);
    }

}
