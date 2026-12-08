using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class InvItem : MonoBehaviour
{
    public GameObject Player;
    public TextMeshProUGUI txt;
    public string amt;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        amt = Player.GetComponent<PlayerItem>().items.Count.ToString();
        txt.text = amt;
    }
}
