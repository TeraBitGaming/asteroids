using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D rb;

    private int currentCooldown = 0;
    
    [SerializeField]
    private int cooldownMax = 30;

    [SerializeField]
    private float moveSpeed = 1;

    [SerializeField]
    private float rotationSpeed = 1;

    [SerializeField]
    private float maxRotationSpeed = 5;

    [SerializeField]
    private bool canMoveBackwards = false;

    [SerializeField]
    private GameObject bullet;

    // Start is called before the first frame update
    void Start()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        rb.AddRelativeForceY(canMoveBackwards ? Input.GetAxis("Vertical") * moveSpeed : Math.Max(0, Input.GetAxis("Vertical")) * moveSpeed);

        if (-maxRotationSpeed < rb.angularVelocity || rb.angularVelocity < maxRotationSpeed)
        {
            rb.AddTorque(-Input.GetAxis("Horizontal") * rotationSpeed);
        }

        if (Input.GetAxis("Jump") >= 1 && currentCooldown <= 0)
        {
            FireWeapon();
            currentCooldown = cooldownMax;
        } 
        else if (currentCooldown > 0)
        {
            currentCooldown--;
        }
    }

    void FireWeapon()
    {
        Transform selfTransform = gameObject.GetComponent<Transform>();
        GameObject newBullet;

        newBullet = Instantiate(bullet, selfTransform.position, selfTransform.rotation);
        newBullet.GetComponent<Rigidbody2D>().AddRelativeForceY(5);
    }
}
