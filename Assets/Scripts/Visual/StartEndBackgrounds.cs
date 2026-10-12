using UnityEngine;

public class StartEndBackgrounds : MonoBehaviour
{
    public MissionManager manager;
    private Vector3 startPos;
    public SpriteRenderer planetSprite;

    private void Start()
    {
        startPos = transform.position;
    }
    public void FixedUpdate()
    {
        transform.position = new Vector3(startPos.x - Mathf.Min((manager.planetProgress),100), 0, 0);
    }
}
