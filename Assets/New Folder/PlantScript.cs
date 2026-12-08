using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class PlantScript : MonoBehaviour
{
    public Sprite[] plantSprite;
    [SerializeField] GameObject pointer;
    private Sprite curSprite;
    private float timer;
    [SerializeField] State state;
    public bool isGrown;
    public bool ground;
    enum State
    {
        Unplantable,
        Plantable,
        Planted,
    }

    void Start()
    {
        pointer = GameObject.Find("Pointer");
        timer = 10f;
        isGrown = false; state = State.Unplantable;
        curSprite = plantSprite[0];
        gameObject.GetComponentInChildren<SpriteRenderer>().sprite = curSprite;
    }

    // Update is called once per frame
    void Update()
    {
        if (state != State.Planted)
        {
            followPointer();
        }
        else
        {
            Planted();
        }

        if(isGrown) { fight(); }

        if(Input.GetMouseButtonDown(0) && state == State.Plantable) 
        {
            state = State.Planted;
        }


    }

    void followPointer()
    {
        transform.position = pointer.transform.position;
    }

    void Planted()
    {

        if (timer > 0)
        {
            timer -= Time.deltaTime;
        }
        else
        {
            curSprite = plantSprite[1];
            gameObject.GetComponentInChildren<SpriteRenderer>().sprite = curSprite;
            isGrown = true;
        }
    }

    void fight()
    {
        //yeah
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Ground") && state != State.Planted)
        {
            Debug.Log("touch");
            ground = true;
            state = State.Plantable;
        }
        if(!collision.gameObject.CompareTag("Ground") && state != State.Planted)
        {
            Debug.Log("colliding");
            ground = false;
            state = State.Unplantable;
        }

    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Ground") && state != State.Planted)
        {
            Debug.Log("staying ground");
            state = State.Plantable;
        }
    }
        private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Ground") && state != State.Planted)
        {
            Debug.Log("untouch");
            state = State.Unplantable;
            
        }

        if (!collision.gameObject.CompareTag("Ground") && state != State.Planted)
        {
            Debug.Log("undone");
            state = State.Plantable;
        }
    }
}
