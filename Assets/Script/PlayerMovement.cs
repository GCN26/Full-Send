using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public GameObject playerObject; 

    public PlayerInput playerInputs;
    InputAction moveAction;

    public float moveSpeed;
    public Vector4 moveClamps;

    void Start()
    {
        playerInputs = new PlayerInput();
        moveAction = playerInputs.Player.Move;
        playerInputs.Enable();
    }

    void Update()
    {
        playerMove(moveAction);
    }

    void playerMove(InputAction moveAction)
    {
        playerObject.transform.position += new Vector3(moveAction.ReadValue<Vector2>().x, moveAction.ReadValue<Vector2>().y, 0).normalized*moveSpeed;
        if (playerObject.transform.position.x > moveClamps.x) { playerObject.transform.position = new Vector3(moveClamps.x, playerObject.transform.position.y, 0); }
        else if (playerObject.transform.position.x < moveClamps.z) { playerObject.transform.position = new Vector3(moveClamps.z, playerObject.transform.position.y, 0); }
    }
}
