using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;
using System;



public class Player : MonoBehaviour
{
    
    public enum PlayerState
    {
        Passive,
        Agressive,
        Dead
    }

    [Header("Moviment")]
    public CharacterController playerController;
    public float playerSpeed;
    public float playerSprint;
    public float currentSpeed;
    public float smoothSpeed;
    Vector3 velocity;

    [Header("Animation")]
    public Animator anim;
    public RuntimeAnimatorController animContoller;

    [Header("Camera")]
    public Transform cansTransform;
    public float turnSmoothTime;
    float turnSmoothVelocity;

    [Header("Gravity")]
    public Transform surfaceCheck;
    public LayerMask surfaceMask;
    public float surfaceDistance;
    public float gravity;
    public bool onSurface;

    public InputSystem_Actions actions;
    

    private CharacterController controller;

    // Start is called before the first frame update
    void Start()
    {
        playerController = GetComponent<CharacterController>();
        anim = GetComponent<Animator>();

        playerSpeed = 2f;
        playerSprint = 5f;
        smoothSpeed = 10f;
        currentSpeed = 0f;
        turnSmoothTime = 0.1f;
        surfaceDistance = 0.4f;
        gravity = -9.8f;

    
    }

    private void Gravity()
    {
        onSurface = Physics.CheckSphere(surfaceCheck.position, surfaceDistance, surfaceMask);

        if (onSurface && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        velocity.y += gravity * Time.fixedDeltaTime;
        playerController.Move(playerSpeed * Time.fixedDeltaTime * velocity.normalized);

        anim.SetBool("onSurface", onSurface);
    }
    // Update is called once per frame
    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 movimento = new Vector3(horizontal, -9.8f, vertical);
        controller.Move(movimento * Time.deltaTime * 5f);
    }


}
