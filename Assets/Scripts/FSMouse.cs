using UnityEngine;
using UnityEngine.InputSystem;

public class FSMouse : MonoBehaviour
{
    public float speed = 1;
    private bool moving;
    private Vector2 moveVec;
    private PlayerInputMaps inputs;
    private InputAction moveInput;
    void Start()
    {
        inputs = new();
        inputs.Enable();
        moveInput = inputs.Player.MoveReticle;
        moveInput.performed += OnMove;
        //Pause input could be handled here maybe
        Cursor.visible = false;
    }

    void Update()
    {
        //NOTE - FIX STUTTERING
        if (moveInput.WasReleasedThisFrame() && !moveInput.WasPerformedThisFrame())
        {
            moving = false;
        }

        if (!moving)
        {
            moveVec = Vector2.zero;

            this.transform.position = new Vector3(Mouse.current.position.value.x, Mouse.current.position.value.y, 0);
        }
        else
        {
            transform.position += new Vector3(moveVec.x, moveVec.y, 0) * speed;
            Mouse.current.WarpCursorPosition(transform.position);
        }
    }
    public void OnMove(InputAction.CallbackContext moveAction)
    {
        moving = true;
        moveVec = moveAction.ReadValue<Vector2>();
    }
}
