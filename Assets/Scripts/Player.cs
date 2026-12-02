using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundCheckDistance = 0.7f;
    [SerializeField] private float jumpForce = 20f;
    [SerializeField] private Rigidbody2D rb;
    public event Action OnJump;
    public float VelocityY => rb.linearVelocityY;

    private void Update()
    {
        Jump();
    }
    
    public bool IsGrounded()
    {
        return Physics2D.Raycast(transform.position, Vector2.down, groundCheckDistance, groundLayer);
    }

    private void Jump()
    {
        if(Input.GetKeyDown(KeyCode.Space) && IsGrounded() && !gameManager.IsGameEnded)
        {
            rb.linearVelocityY = jumpForce;
            OnJump?.Invoke();
        }
    }

}
