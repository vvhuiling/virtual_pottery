using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelfRoute : MonoBehaviour
{
    public float Speed = 720;

    private void Update()
    {
        transform.Rotate(Vector3.up, Speed * Time.deltaTime);
    }
}
