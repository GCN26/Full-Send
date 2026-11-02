using UnityEngine;
using UnityEngine.InputSystem;

public class FSMouse : MonoBehaviour
{
    public float speed = 1;
    private float actualSpeed = 1;
    private bool moving;
    private bool slowed;
    private Vector2 moveVec;
    private PlayerInputMaps inputs;
    private InputAction moveInput, slowInput;
    void Start()
    {
        inputs = new();
        inputs.Enable();
        moveInput = inputs.Player.MoveReticle;
        slowInput = inputs.Player.SlowCursor;

        moveInput.performed += OnMove;
        slowInput.performed += SlowCursor;

        Cursor.visible = false;
        actualSpeed = speed;
    }

    void Update()
    {
        //NOTE - FIX STUTTERING
        if (!moveInput.IsPressed())
        {
            moving = false;
        }
        if (!slowInput.IsPressed())
        {
            slowed = false;
        }

        if(slowed) {
            actualSpeed = speed / 4;
        }
        else
        {
            actualSpeed = speed;
        }

        if (!moving)
        {
            moveVec = Vector2.zero;

            this.transform.position = new Vector3(Mouse.current.position.value.x, Mouse.current.position.value.y, 0);
        }
        else
        {
            transform.position += new Vector3(moveVec.x, moveVec.y, 0) * actualSpeed;
            Mouse.current.WarpCursorPosition(transform.position);
        }
    }
    public void OnMove(InputAction.CallbackContext moveAction)
    {
        moving = true;
        moveVec = moveAction.ReadValue<Vector2>();
    }
    public void SlowCursor(InputAction.CallbackContext moveAction)
    {
        slowed = true;
    }
}
