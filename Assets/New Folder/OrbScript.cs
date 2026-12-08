using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;


public class OrbScript : MonoBehaviour
{
    public List<Transform> targets = new List<Transform>();
    public GameObject line;
    public GameObject star;
    public GameObject focusStar;
    public int selectedLine;
    public string spellCode = "";

    public Vector3 directionVector;
    private void Awake()
    {

    }
    void Start()
    {
        for (int i = 0; i < star.transform.childCount; i++)
        { 
            targets.Add(star.transform.GetChild(i));
        }
        GameObject Clonestar = Instantiate(star);
        Clonestar.transform.SetParent(transform);
        Clonestar.GetComponent<RectTransform>().position = transform.position;
        focusStar = GameObject.FindGameObjectWithTag("Active");
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E)) { setStar(); }
        if (Input.GetAxisRaw("Mouse ScrollWheel") > 0) //forward
        {
            selectedLine += 1;
            moveLine(-1);
        }
        else if (Input.GetAxisRaw("Mouse ScrollWheel") < 0) //backward
        {
            selectedLine -= 1;
            moveLine(1);
        }
    }

    void moveLine(int dir)
    {
        if (selectedLine > 7) { selectedLine = 0; }
        if (selectedLine < 0) { selectedLine = 7; }
        switch (selectedLine)

        {
            case 0: { 
                    directionVector = new Vector3(0, 25, 0);
                    line.transform.position = focusStar.transform.position + directionVector; line.transform.Rotate(new Vector3(0, 0, 45 * dir)); break; 
                }
            case 1: {
                    directionVector = new Vector3(25, 25, 0);
                    line.transform.position = focusStar.transform.position + directionVector; line.transform.Rotate(new Vector3(0, 0, 45 * dir)); break; 
                }
            case 2: { 
                    directionVector = new Vector3(25, 0, 0);
                    line.transform.position = focusStar.transform.position + directionVector; line.transform.Rotate(new Vector3(0, 0, 45 * dir)); break; 
                }
            case 3: {
                    directionVector = new Vector3(25, -25, 0);
                    line.transform.position = focusStar.transform.position + directionVector; line.transform.Rotate(new Vector3(0, 0, 45 * dir)); break; 
                }
            case 4: {
                    directionVector = new Vector3(0, -25, 0);
                    line.transform.position = focusStar.transform.position + directionVector; line.transform.Rotate(new Vector3(0, 0, 45 * dir)); break; 
                }
            case 5: {
                    directionVector = new Vector3(-25, -25, 0);
                    line.transform.position = focusStar.transform.position + directionVector; line.transform.Rotate(new Vector3(0, 0, 45 * dir)); break; 
                }
            case 6: {
                    directionVector = new Vector3(-25, 0, 0);
                    line.transform.position = focusStar.transform.position + directionVector; line.transform.Rotate(new Vector3(0, 0, 45 * dir)); break; 
                }
            case 7: {
                    directionVector = new Vector3(-25, 25, 0);
                    line.transform.position = focusStar.transform.position + directionVector; line.transform.Rotate(new Vector3(0, 0, 45 * dir)); break; 
                }
        }
    }

    void setStar()
    {
        spellCode += $"{selectedLine}";
        focusStar.tag = "Untagged";
        GameObject cloneStar = Instantiate(star);
        cloneStar.transform.SetParent(transform);
        cloneStar.GetComponent<RectTransform>().position = line.transform.position + directionVector;
        focusStar = GameObject.FindGameObjectWithTag("Active");
        line.transform.position = focusStar.transform.position + directionVector;
    }
}
