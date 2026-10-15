using UnityEngine;

public class TitleScreenShips : MonoBehaviour
{
    public Vector2 startPos, endPos;
    public float speed = 1;
    public float loopTimer = 0;
    public float loopTime = 1;
    public float startOffset;

    void Start()
    {
        loopTimer -= startOffset;
        transform.position = startPos;
    }

    void Update()
    {
        loopTimer += Time.deltaTime * speed;
        transform.position = Vector2.Lerp(startPos, endPos, loopTimer);
        if(loopTimer > loopTime)
        {
            loopTimer = 0;
        }
    }
}
