using UnityEngine;
using UnityEngine.InputSystem;

public class UserInputJump : MonoBehaviour
{

    [SerializeField]
    private InputActionReference jumpAction;
    [SerializeField]
    private PlayerManager playerManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if (jumpAction.action.WasPressedThisFrame())
        {
            playerManager.Jump();
        }
    }
}
