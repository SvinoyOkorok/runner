using Unity.VisualScripting;
using UnityEditor.Callbacks;
using UnityEngine;

public class PlayerVisual : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private Player player;
    [SerializeField] private GameManager gameManager;

    private void OnEnable()
    {
        player.OnJump += JumpVisual;
        gameManager.OnLose += DeathVisual;
    }

    private void OnDisable()
    {
        player.OnJump -= JumpVisual;
        gameManager.OnLose -= DeathVisual;
    }

    private void Update()
    {
        RunVisual();
    }

    private void JumpVisual()
    {
        animator.SetTrigger("Jump");
        animator.SetBool("Grounded", false);
    }

    private void RunVisual()
    {
        if(player.IsGrounded() && player.VelocityY <= 0)
        {
            animator.SetBool("Grounded", true);  
        }
    }

    private void DeathVisual()
    {
        animator.SetTrigger("Death");
    }
}
