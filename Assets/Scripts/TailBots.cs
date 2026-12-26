using System.Collections;
using System.Collections.Generic;

using UnityEngine;

public class TailBots : MonoBehaviour
{
    public Animator Animator;
    public RaycastHit Hit;
    public bool SameStrip;
    public float p;
    public void Start()
    {
        Animator = GetComponent<Animator>();
        p = 0.75f;
    }
    public void Startrun()
    {
        Animator.SetTrigger("run");
    }
    public void Update()
    {
        Physics.Raycast(transform.position, -gameObject.transform.up, out Hit, 10);
        Debug.DrawRay(new Vector3(transform.position.x, p, transform.position.z), -transform.up * 10, Color.red); ;
        if (Hit.collider != null)
        {
            if (Hit.collider.tag == "Strip")
            {
                if (GetComponentInChildren<SkinnedMeshRenderer>().material.color != Hit.collider.GetComponent<MeshRenderer>().material.color)
                {
                    SameStrip = true;
                }
                else
                {
                    SameStrip = false;
                }
            }
            else
            {
                SameStrip = false;

            }
        }
    }
    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Gate")
        {
            if(gameObject.tag=="Player")
            {
                if (AudioManager.instance)
                {
                    AudioManager.instance.Play("colorchange");
                }
            }
            GetComponentInChildren<SkinnedMeshRenderer>().material = collision.gameObject.transform.parent.GetComponent<Gates>().materofthisgate;
        }
        if (collision.gameObject.tag == "ColorIn")
        {
            Animator.SetTrigger("sneakwalk");
            collision.gameObject.transform.parent.GetComponent<GunTower>().BotOnStrip.Add(gameObject);
        }
        if (collision.gameObject.tag == "ColorOut")
        {
            collision.gameObject.transform.parent.GetComponent<GunTower>().BotOnStrip.Remove(gameObject);
            Animator.SetTrigger("run");
        }
        if(collision.gameObject.tag=="Player")
        {
            if (gameObject.tag != "Player")
            {
                if (PlayerController.Instance.Final)
                {
                    PlayerController.Instance.Scaleupforfinal(gameObject);

                }
            }
        }
        if (collision.gameObject.tag == "cones")
        {
            if (gameObject.tag != "Player")
            {
                KillTheBot();
                if (AudioManager.instance)
                {
                    AudioManager.instance.Play("kill");
                }
                Destroy(collision.gameObject);
            }
        }
    }
    public bool LaserForColorDown()
    {
        return false;
    }

  
    public void KillTheBot()
    {
        PlayerController.Instance.TailBots.Remove(gameObject);
        Animator.SetTrigger("Die");
        Destroy(GetComponent<TailBots>());
    }

  
}
