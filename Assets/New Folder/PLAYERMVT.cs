using System.Collections;
using System.Collections.Generic;
using Unity.Burst.CompilerServices;
using Unity.VisualScripting;
using UnityEditor.Build;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;

public class PLAYERMVT : MonoBehaviour
{
    public GameObject prefab;
    public float speed;
    public GameObject pointer;
    public Vector3 directionVector;
    Vector3 mousePos;
    public InputAction playerMovement;
    public InputAction playerMouse;

    bool IsGrounded;
    private void OnEnable()
    {
        playerMovement.Enable();
        playerMouse.Enable();
    }
    private void OnDisable()
    {
        playerMovement.Disable();
        playerMouse.Disable();
    }
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
        directionVector = playerMovement.ReadValue<Vector2>();
        transform.position += directionVector * speed * Time.deltaTime;

        mousePos = Input.mousePosition;
        mousePos = Camera.main.ScreenToWorldPoint(mousePos);
        pointer.transform.position = Vector2.Lerp(pointer.transform.position, mousePos, 0.1f);

        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            Instantiate(prefab, pointer.transform.position, transform.rotation);
        }
    }



}
