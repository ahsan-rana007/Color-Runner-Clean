using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class EndBot : MonoBehaviour
{
    public GameObject EnemyBot;
    public GameObject PlayerBot;
    public Image Slider;

    public void Start()
    {
        Rigidbody[] ene = EnemyBot.GetComponentsInChildren<Rigidbody>();
        for(int i=0;i<ene.Length;i++)
        {
            ene[i].isKinematic = true;
        }
    }

    public IEnumerator fight()
    {
        yield return new WaitForSeconds(1f);
        EnemyBot.GetComponent<Animator>().SetTrigger("kick");
        PlayerBot.GetComponent<Animator>().SetTrigger("kick");
        Slider.fillAmount -= 0.2f;
        if(Slider.fillAmount==0)
        {
            EnemyBot.GetComponent<Animator>().enabled=false;
            PlayerBot.GetComponent<Animator>().SetTrigger("idle");
            Rigidbody[] ene = EnemyBot.GetComponentsInChildren<Rigidbody>();
            for (int i = 0; i < ene.Length; i++)
            {
                ene[i].isKinematic = false;
            }
            yield return new WaitForSeconds(1.5f);
            StartCoroutine(Ui.Instance.DeclareWin());
        }
        else
        {
        StartCoroutine(fight());
        }
        
    }

   public IEnumerator startkill()
    {
        yield return new WaitForSeconds(0.25f);
        StartCoroutine(fight());
    }
}
