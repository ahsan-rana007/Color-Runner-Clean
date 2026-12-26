using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spine : MonoBehaviour
{
    public float spinespeed;
    // Start is called before the first frame update
    void Start()
    {
        spinespeed = 100f;
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(Vector3.forward * spinespeed * Time.deltaTime);

    }
}
