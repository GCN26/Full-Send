using UnityEngine;

public class StartEndBackgrounds : MonoBehaviour
{
    Blackboard blackboard = GlobalBlackboard.blackboard;
    private Vector3 startPos;
    public SpriteRenderer planetSprite;

    private void Start()
    {
        startPos = transform.position;
    }
    public void FixedUpdate()
    {
        transform.position = new Vector3(startPos.x - Mathf.Min((blackboard.missionProgress*100),100), 0, 0);
    }
}
