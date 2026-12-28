using UnityEngine;

[RequireComponent(typeof(Animator))]
public class Player : MonoBehaviour
{
    [SerializeField]
    private PlayerManager playerManager;
    private Animator animator;
    void Start()
    {
        TryGetComponent<Animator>(out animator);
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            animator.SetBool("isGrounded", true);
        }

        if (collision.gameObject.CompareTag("Obstacle"))
        {
            GameManager.stopGame();
        }
    }
}
