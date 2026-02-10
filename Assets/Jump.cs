using UnityEngine;
using UnityEngine.InputSystem;

public class Jump : MonoBehaviour
{
    public float jumpHeight = 1.5f; // How high the jump goes
    public InputActionReference jumpAction; // Reference to the A button

    private bool canJump = true;

    void Start()
    {
        if (jumpAction != null)
        {
            jumpAction.action.performed += ctx => JumpUp();
            jumpAction.action.Enable();
        }
    }

    void JumpUp()
    {
        if (canJump)
        {
            transform.position += new Vector3(0, jumpHeight, 0);
            canJump = false;
            Invoke(nameof(ResetJump), 1f); // Cooldown before next jump
        }
    }

    void ResetJump()
    {
        canJump = true;
    }
}
