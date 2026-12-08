using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class PlayerItem : MonoBehaviour
{
    public GameObject[] objects;
    public List<GameObject> items;
    GameObject tempItem;
    // Start is called before the first frame update
    void Start()
    {
        items = new List<GameObject>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void checkItem(int ID)
    {
        for (int i = 0; i < objects.Length; i++)
        {
            if (objects[i].GetComponent<ItemScript>().ID == ID)
            {
                tempItem = objects[i];
                items.Add(tempItem);
                Debug.Log(tempItem);
            }
        }
    }
}
