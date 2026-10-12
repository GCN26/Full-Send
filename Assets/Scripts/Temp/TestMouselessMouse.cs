using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class TestMouselessMouse : MonoBehaviour
{
    public float speed = 1;
    private bool moving;
    public Vector2 moveVec;
    [SerializeField] private EventSystem eventSystem;
    private PlayerInputMaps inputs;
    private InputAction moveInput;
    void Start()
    {
        inputs = new();
        inputs.Enable();
        moveInput = inputs.Player.Move;
        moveInput.performed += OnMove;
        Cursor.visible = false;
    }

    void Update()
    {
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
            transform.position += new Vector3(moveVec.x, moveVec.y, 0) * speed * Time.timeScale;
            Mouse.current.WarpCursorPosition(transform.position);
        }
    }
    public void OnMove(InputAction.CallbackContext moveAction)
    {
        moving = true;
        moveVec = moveAction.ReadValue<Vector2>();
    }
}
