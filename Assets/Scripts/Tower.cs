using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tower : MonoBehaviour
{
    public GameObject barrel;
    public GameObject bulletPoint;
    public GameObject strip;
    public GameObject BulletEffect;
   
    public void Shoot(GameObject Bot)
    {
        barrel.transform.LookAt(Bot.transform.position);
        BulletEffect.GetComponent<ParticleSystem>().Play();
        if (AudioManager.instance)
        {
            AudioManager.instance.Play("bullet");
        }

    }
}
