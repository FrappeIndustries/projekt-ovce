using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour {
    public CharacterController2D controller;

    public Rigidbody2D rb;
    public float acceleration = 3f;
    public float maxSpeed = 200f;
    
    float horizontalMove = 0f;
    float input = 0f;

    void Update () {
        input = Input.GetAxisRaw("Horizontal");
        Debug.Log(rb.linearVelocity.x.ToString());
    
    }

    void FixedUpdate () {
        horizontalMove = Math.Clamp(horizontalMove + input * acceleration, -maxSpeed, maxSpeed);
        controller.Move(horizontalMove * Time.fixedDeltaTime, false, false);
    }

}