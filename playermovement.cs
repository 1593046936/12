using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class playermovement : MonoBehaviour
{
    [SerializeField] private float movespeed = 5f;
    private Rigidbody2D rb;
    private Vector2 moveinput;
    private Animator animator;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        rb.velocity = moveinput * movespeed;
    }
    public void Move(InputAction.CallbackContext context)
    {
        animator.SetBool("isWalking",true);

        if (context.canceled)
        {
            animator.SetBool("isWalking", false);
            animator.SetFloat("LastInputX", moveinput.x);
            animator.SetFloat("LastInputY", moveinput.y);
        }
        moveinput = context.ReadValue<Vector2>();
        animator.SetFloat("Input_X", moveinput.x);
        animator.SetFloat("Input_Y", moveinput.y);
    }

}
