using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    [SerializeField] private Animator playerAnimator;
    [SerializeField] private Rigidbody2D playerRigidbody;
    [SerializeField] private float jumpStrength;

    void Start()
    {
        playerAnimator.SetBool("isRunning", true);
    }

    void Update()
    {
        
    }

    public void Jump()
    {
        if (playerAnimator != null)
        {
            if (playerAnimator.GetBool("isGrounded"))
            {
                playerAnimator.SetTrigger("Jump");
                playerRigidbody.AddForceY(jumpStrength);
                playerAnimator.SetBool("isGrounded", false);
            }
        }
    }
}
