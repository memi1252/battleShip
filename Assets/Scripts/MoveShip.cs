using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;

public class MoveShip : MonoBehaviour
{
    public float moveSpeed = 5f;
    public Vector3 rotation = new Vector3(0f, 0f, 0f);
    
    private Rigidbody rb;
    public GameObject camera;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        camera.SetActive(true);
        transform.position = new Vector3(10, 1, 10);
        GameManager.instance.shipScript = transform.GetComponent<ShipScript>();
    }

    private void Update()
    {
        rotation = transform.rotation.eulerAngles;
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        Vector3 moveDirection = v * transform.up;
        float velocityY = rb.velocity.y;
        moveDirection *= moveSpeed;
        rb.velocity = new Vector3(moveDirection.x, velocityY, moveDirection.z);
        float angle = transform.rotation.eulerAngles.y + h * 10 * Time.deltaTime;
        transform.rotation = Quaternion.Euler(-90, angle, 0);
    }
}
