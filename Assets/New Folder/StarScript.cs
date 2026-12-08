using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StarScript : MonoBehaviour
{
    public bool isActive;
    private void Awake()
    {
        gameObject.tag = "Active";
    }
}
