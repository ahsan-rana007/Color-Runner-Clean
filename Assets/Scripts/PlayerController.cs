using System.Collections;
using System.Collections.Generic;

using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Vector3 startPos, endPos;
    public Animator Animator;
    public Transform curBodyPart, PrevBodyPart;
    public GameObject NewTailBot;
    public bool Movement;
    public bool FirstTouch;
    public bool Final;
    public bool Formalmove;
    public int PlayerInLine;
    public float Dis;
    public float Speed;
    public float mindistance;
    public float Curspeed;
    public float p;
    public float RotationSpeed;
    public float ForwardSpeed;
    public List<GameObject> TailBots;
    public static PlayerController Instance;
    public bool alive;
    private void Awake()
    {
        if (!Instance)
        {
            Instance = this;
        }
    }
    void Start()
    {
        Speed = 5;
        FirstTouch = true;
        Animator = GetComponent<Animator>();
        p = 10f;
        mindistance = 0.5f;
        RotationSpeed = 10;
        ForwardSpeed = 5;
        alive = true;
    }
    public void Update()
    {
        if (Input.GetMouseButtonDown(0) && FirstTouch)
        {
            Animator.SetTrigger("run");
            FirstTouch = false;
            Movement = true;
            for (int i = 1; i < TailBots.Count; i++)
            {
                TailBots[i].GetComponent<TailBots>().Startrun();
            }
        }
        if (TailBots.Count == 1 && alive)
        {
            alive = false;
            Movement = false;
            StartCoroutine(Ui.Instance.DeclareFail());
            Animator.SetTrigger("Die");
        }
        if (Input.GetMouseButtonDown(0))
        {
            startPos = Camera.main.ScreenToViewportPoint(Input.mousePosition);
        }
        if (Input.GetMouseButton(0))
        {
            if (Movement)
            {
                Curspeed = Speed;
                if (Input.GetMouseButton(0))
                {
                    endPos = Camera.main.ScreenToViewportPoint(Input.mousePosition);
                    Vector3 diff = endPos - startPos;
                    transform.position += new Vector3(diff.x, 0, 0) * 360 * Time.smoothDeltaTime;
                    transform.position = new Vector3(Mathf.Clamp(transform.position.x, -1.75f, 1.75f), transform.position.y, transform.position.z);
                    startPos = endPos;
                }
            }
        }
    }

    public void FixedUpdate()
    {
        if (Formalmove)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, transform.position.z + Time.deltaTime * ForwardSpeed);
            Move();
        }
        if (Movement)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, transform.position.z + Time.deltaTime * ForwardSpeed);
            Move();
        }
        if (Final)
        {
            Move();
        }
    }
    public void Move()
    {
        for (int i = 1; i < TailBots.Count; i++)
        {
            curBodyPart = TailBots[i].transform;
            PrevBodyPart = TailBots[i - 1].transform;
            Dis = Vector3.Distance(PrevBodyPart.position, curBodyPart.position);
            Vector3 newPos = PrevBodyPart.position;
            newPos.y = TailBots[0].transform.position.y;
            float T = p * Time.deltaTime;
            curBodyPart.transform.position = Vector3.Slerp(curBodyPart.position, newPos, T);
            curBodyPart.transform.rotation = Quaternion.Slerp(curBodyPart.rotation, PrevBodyPart.rotation, T);
        }
    }

    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "EmptyBlue")
        {
            if (collision.gameObject.GetComponentInChildren<SkinnedMeshRenderer>().material.color == GetComponentInChildren<SkinnedMeshRenderer>().material.color)
            {
                collision.gameObject.tag = "Untagged";
                AddABot(GetComponentInChildren<SkinnedMeshRenderer>().material);
                if (AudioManager.instance)
                {
                    AudioManager.instance.Play("Merge");
                }
                Destroy(collision.gameObject);
            }
            else
            {
                KillABotInTail();
                Destroy(collision.gameObject);
            }
        }
        if (collision.gameObject.tag == "ColorIn")
        {
            ForwardSpeed = 2;
        }
        if (collision.gameObject.tag == "ColorOut")
        {
            ForwardSpeed = 5;
        }
        if (collision.gameObject.tag == "cones")
        {
            KillABotInTail();
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.tag == "End")
        {
            collision.gameObject.GetComponentInParent<EndBot>().PlayerBot = gameObject;
            Movement = false;
            Formalmove = false;
            Final = true;
            Animator.SetTrigger("idle");
            CameraMovement.Instance.AllMostOver();
            alive = false;
            StartCoroutine(collision.gameObject.GetComponentInParent<EndBot>().startkill());
        }
        if (collision.gameObject.tag == "Aline")
        {
            Movement = false;
            Formalmove = true;
            transform.position = new Vector3(0, transform.position.y, transform.position.z);
        }
    }
    public void AddABot(Material m1)
    {
        GameObject lastBot = TailBots[TailBots.Count - 1];
        GameObject temp = Instantiate(NewTailBot, lastBot.transform.position, Quaternion.identity);
        temp.GetComponentInChildren<SkinnedMeshRenderer>().material = m1;
        TailBots.Add(temp);
        temp.GetComponent<TailBots>().Startrun();
    }
    public void KillABotInTail()
    {
        GameObject temp = TailBots[1];
        TailBots.RemoveAt(1);
        temp.GetComponent<TailBots>().KillTheBot();
        //  Destroy(temp);
        if (AudioManager.instance)
        {
            AudioManager.instance.Play("kill");
        }

    }
    public void Scaleupforfinal(GameObject bot)
    {
        TailBots.Remove(bot);
        transform.localScale += new Vector3(0.1f, 0.1f, 0.1f);
        Destroy(bot);
    }


}
