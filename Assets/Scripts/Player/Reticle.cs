using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

public class Reticle : MonoBehaviour
{
    public GameObject reticle;
    public bool usingMouse;
    public void moveReticle(InputAction.CallbackContext moveReticle)
    {
        reticle.transform.position = Camera.main.ScreenToWorldPoint(moveReticle.ReadValue<Vector2>());
        reticle.transform.position = new(reticle.transform.position.x, reticle.transform.position.y, 0);
    }
}
