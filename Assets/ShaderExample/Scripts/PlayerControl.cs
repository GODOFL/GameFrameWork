using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControl : MonoBehaviour
{

    private bool canWalk;
    public float speed;
    private Vector2 moveDir;

    private PlayerController inputControl;

    private void Awake() {
        inputControl = new PlayerController();

        inputControl.Gameplay.walk.performed += ctx =>{
            canWalk = true;
        };

        inputControl.Gameplay.walk.canceled += ctx => {
            canWalk = false;
        };

        inputControl.Enable();
    }

    private void OnEnable() {

    }

    private void OnDisable() {

        inputControl.Disable();
    }

    private void Update() {
        moveDir = inputControl.Gameplay.walk.ReadValue<Vector2>();

        if(canWalk){
            Walk();
        }
    }

    private void Walk(){
        transform.position += new Vector3(moveDir.x * speed * Time.deltaTime, 0, moveDir.y * speed * Time.deltaTime);
    }
}
