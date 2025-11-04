using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public Vector2 momentInput;
    [SerializeField]
    public float moveSpeed = 0.8f;
    public Rigidbody2D rb;
    public Animator animator;
    private void FixedUpdate()
    {
        if (momentInput != Vector2.zero)
        {
            rb.MovePosition(rb.position + moveSpeed * Time.fixedDeltaTime * momentInput);
        }
    }
    public void Move(InputAction.CallbackContext context)
    {
        momentInput = context.ReadValue<Vector2>();
    }
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        animator.SetFloat("Hori", momentInput.x);
        animator.SetFloat("Vert", momentInput.y);
        animator.SetFloat("Speed", momentInput.sqrMagnitude);
    }

}
