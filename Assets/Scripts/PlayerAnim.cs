using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnim : MonoBehaviour
{
    private Animator anim;
    private Rigidbody2D rb;
    private PlayerMove pm;
    private void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        pm = GetComponent<PlayerMove>();
    }
    private void Update()
    {
        if (pm.isGrounded)
        {
            anim.SetBool("isJumping", false);
            anim.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));
        }
        else
        {
            anim.SetFloat("Speed", 0);
            anim.SetBool("isJumping", true);
        }
    }
}