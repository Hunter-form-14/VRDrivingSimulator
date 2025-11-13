using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotationManager : MonoBehaviour
{
    Vector3 vec;

    void Start()
    {
        vec = new Vector3(Random.value * 0.1f, Random.value * 0.1f, Random.value * 0.1f);
    }

    void Update()
    {
        transform.Rotate(vec);
    }
}
