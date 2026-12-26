using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WheelGround : MonoBehaviour
{
    public Vector3 LeftPos;
    public Vector3 RightPos;
    public float Speed,spinespeed;
    public Vector3 goingpos;
    // Start is called before the first frame update
    void Start()
    {
        Speed = Random.Range(1.45f,5);
        spinespeed = 100;
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(Vector3.forward * spinespeed * Time.deltaTime);
        transform.localPosition = Vector3.MoveTowards(transform.localPosition, goingpos, Speed * Time.deltaTime);
        if(transform.localPosition==goingpos)
        {
            if(goingpos==LeftPos)
            {
                goingpos = RightPos;
            }
            else
            {
                goingpos = LeftPos;
            }
        }
    }
}
