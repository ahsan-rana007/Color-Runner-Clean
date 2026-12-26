using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EmptyBots : MonoBehaviour
{
    public Animator Animator;
    // Start is called before the first frame update
    void Start()
    {
        Animator = GetComponent<Animator>();
        Animator.SetTrigger("idle");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
