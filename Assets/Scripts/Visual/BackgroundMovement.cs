using UnityEngine;

public class BackgroundMovement : MonoBehaviour
{
    [SerializeField]
    [Range(-150f,0f)]
    private float position;
    [SerializeField]
    [Range(-150f, 0f)]
    private float targetPosition;
    [SerializeField]
    private float scrollSpeed = 1;
    [SerializeField]
    private bool paused;
    private void FixedUpdate()
    {
        //Pause if mission is paused
        if (!paused)
        {
            position -= Time.fixedDeltaTime*scrollSpeed;
            if (position <= targetPosition)
            {
                position = 0;
            }
        }
        transform.position = new(position, this.transform.position.y, 0);

    }
}
