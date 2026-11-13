using System.Collections;
using UnityEngine;

public class RepairDrone : MonoBehaviour
{
    public TurretBaseClass repairTarget;
    public SpriteRenderer mainRenderer, shadowRenderer;
    public int healAmount;
    private Vector3 followOffset = new(0, 1f, 0);
    private bool droneMoving;
    private Coroutine moveCoroutine;
    private Coroutine healCoroutine;
    private Vector3 targetPos;
    private float moveSpeed = 9;
    private float healTime = 1.5f;
    private bool hasHealed = false;
    private int shadowFrame;

    [SerializeField] private Sprite[] droneSprites, shadowSprites;

    private void Update()
    {
        moveToTarget();
        if(repairTarget != null && transform.position == repairTarget.transform.position + followOffset && healCoroutine == null)
        {
            healCoroutine = StartCoroutine(healTarget());
        }
    }
    protected void moveToTarget()
    {
        if (repairTarget != null && !droneMoving)
        {
            Vector3 direction = repairTarget.transform.position - this.transform.position;

            direction = (repairTarget.transform.position + followOffset) - this.transform.position;

            //direction = new Vector3(direction.x / Mathf.Abs(direction.x), direction.y / Mathf.Abs(direction.y), 0);
            direction.Normalize();
            direction = new Vector3(Mathf.RoundToInt(direction.x), Mathf.RoundToInt(direction.y), 0);
            if (moveCoroutine == null) moveCoroutine = StartCoroutine(moveShip(direction, this.transform.position));
        }
    }

    IEnumerator moveShip(Vector3 moveVec, Vector3 currentPos)
    {
        droneMoving = true;
        if (moveVec.x == 0 && moveVec.y == 0) droneMoving = false;

        Vector3Int newMoveVec = new Vector3Int((int)moveVec.x, (int)moveVec.y, 0) + new Vector3Int((int)currentPos.x, (int)currentPos.y, 0);
        targetPos = newMoveVec;

        while ((newMoveVec - transform.position).sqrMagnitude > Mathf.Epsilon && droneMoving)
        {
            //Move position of ship to new position
            transform.position = Vector3.MoveTowards(transform.position, newMoveVec, moveSpeed * Time.deltaTime);
            //Debug.Log(newMoveVec);
            yield return null;
        }

        transform.position = newMoveVec;
        droneMoving = false;
        moveCoroutine = null;
    }

    IEnumerator healTarget()
    {
        float timer = 0;
        while(timer < healTime)
        {
            timer += Time.deltaTime;
            animateDrone(timer);
            animateShadow();

            if(Mathf.RoundToInt(timer * droneSprites.Length) == 5 && !hasHealed)
            {
                hasHealed = true;
                repairTarget.Heal(healAmount);
                shadowRenderer.gameObject.transform.position = repairTarget.transform.position;// - new Vector3(0,0.5f,0);
                shadowRenderer.gameObject.SetActive(true);
            }

            yield return null;
        }
        Destroy(gameObject);
    }
    private void animateDrone(float timer)
    {
        mainRenderer.sprite = droneSprites[Mathf.Min(droneSprites.Length-1,Mathf.RoundToInt(timer*droneSprites.Length))];
    }
    private void animateShadow()
    {
        shadowRenderer.sprite = shadowSprites[shadowFrame % 2];
        if (shadowFrame > 2) shadowFrame = 0;
    }
}
