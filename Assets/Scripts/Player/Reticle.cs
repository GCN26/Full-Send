using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Reticle : MonoBehaviour
{
    public GameObject reticle;
    public bool usingMouse;
    public Vector2Int reticlePos;

    [SerializeField]
    private PlayerMovement player;
    private Blackboard blackboard;

    [SerializeField]
    private Vector2 moveVec;
    private bool retMoving;

    [SerializeField]
    private float moveSpeed = 1;
    [SerializeField]
    private float holdTime = 0;
    public Coroutine moveCoroutine;

    private void Start()
    {
        blackboard = GlobalBlackboard.blackboard;
    }
    private void Update()
    {
        if (moveVec != Vector2.zero && moveCoroutine == null)
        {
            if (transform.position.x > blackboard.playAreaClamps.x)
            {
                moveVec.x = Mathf.Min(moveVec.x, 0);
            }
            else if (transform.position.x < blackboard.playAreaClamps.z)
            {
                moveVec.x = Mathf.Max(moveVec.x, 0);
            }
            if (transform.position.y > blackboard.playAreaClamps.y)
            {
                moveVec.y = Mathf.Min(moveVec.y, 0);
            }
            else if (transform.position.y < blackboard.playAreaClamps.w)
            {
                moveVec.y = Mathf.Max(moveVec.y, 0);
            }
            if (!retMoving) moveCoroutine = StartCoroutine(moveReticleCo(new Vector3(moveVec.x, moveVec.y, 0), this.transform.position));
        }
    }
    public void moveReticle(InputAction.CallbackContext moveReticle)
    {
        moveVec = moveReticle.ReadValue<Vector2>();
        moveVec = new(Mathf.RoundToInt(moveVec.x), Mathf.RoundToInt(moveVec.y));
    }
    IEnumerator moveReticleCo(Vector3 moveVec, Vector3 currentPos)
    {
        retMoving = true;
        Vector3Int newMoveVec = new Vector3Int((int)moveVec.x, (int)moveVec.y, 0) + new Vector3Int((int)currentPos.x, (int)currentPos.y, 0);

        float timer = 0;

        while ((newMoveVec - transform.position).sqrMagnitude > Mathf.Epsilon && retMoving)
        {
            //Move position of reticle to new position
            transform.position = Vector3.MoveTowards(transform.position, newMoveVec, moveSpeed * Time.deltaTime);
            yield return null;
        }
        if (retMoving)
        {
            transform.position = newMoveVec;
            reticlePos = new((int)transform.position.x, (int)transform.position.y);
        }

        while(timer < holdTime)
        {
            timer += Time.deltaTime;
            yield return null;
        }
        
        retMoving = false;
        moveCoroutine = null;
    }
}
