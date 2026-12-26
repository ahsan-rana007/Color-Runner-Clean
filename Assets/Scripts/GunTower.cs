using System.Collections;
using System.Collections.Generic;

using UnityEngine;

public class GunTower : MonoBehaviour
{
    public GameObject Gun1;
    public GameObject Gun2;
    public GameObject BulletEffect;
    public List<GameObject> BotOnStrip;
    public bool botOut;
    void Start()
    {
        botOut = true;
        StartCoroutine(killintroder());
    }
    void Update()
    {

    }

    public IEnumerator killintroder()
    {
        if (BotOnStrip.Count > 1)
        {
            if (BotOnStrip[1].GetComponent<TailBots>().SameStrip)
            {
                Gun1.GetComponent<Tower>().Shoot(BotOnStrip[1]);
                Gun2.GetComponent<Tower>().Shoot(BotOnStrip[1]);
                BotOnStrip[1].GetComponent<TailBots>().KillTheBot();
                BotOnStrip.RemoveAt(1);
                yield return new WaitForSeconds(0.3f);
            }
        }
        yield return new WaitForSeconds(0.1f);
        StartCoroutine(killintroder());
    }
}
