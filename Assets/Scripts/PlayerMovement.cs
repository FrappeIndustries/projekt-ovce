using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour {
    public CharacterController2D controller;

    public Rigidbody2D rb;

    public float runSpeed = 40f;

    float horizontalMove = 0f;

    void Update () {
        horizontalMove = Input.GetAxisRaw("Horizontal") * runSpeed;
        Debug.Log(rb.linearVelocity.x.ToString());
    
    }

    void FixedUpdate () {
        controller.Move(horizontalMove * Time.fixedDeltaTime, false, false);
    }

}