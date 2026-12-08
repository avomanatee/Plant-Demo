using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ItemScript : MonoBehaviour
{
    public string itemName;
    public int ID;
    public bool Equip;
    public bool Material;
    public bool Usable;
    PlayerItem pI;
    public GameObject player;

    private void Start()
    {
        player = GameObject.Find("Player");
        pI = player.GetComponent<PlayerItem>();

    }
    private void Update()
    {
        if (Vector2.Distance(transform.position, player.transform.position) < 2)
        {
           pI.checkItem(ID);
            Destroy(gameObject);
        }
    }

}




