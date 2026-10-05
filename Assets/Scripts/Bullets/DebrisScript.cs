using UnityEngine;

public class DebrisScript : MonoBehaviour
{
    [SerializeField]
    private Rigidbody2D rb;
    [SerializeField]
    private float startingAngle;
    [SerializeField]
    private float speed;
    [SerializeField]
    private float hp;

    void OnEnable()
    {
        launchDebris(speed, startingAngle);
    }
    public void launchDebris(float speed, float startingAngle)
    {
        GlobalBlackboard.blackboard.checkForDebris();
        rb.AddForce(new Vector2(Mathf.Sin(startingAngle)*-1, Mathf.Cos(startingAngle))*speed,ForceMode2D.Impulse);
    }
    private void OnDestroy()
    {
        GlobalBlackboard.blackboard.checkForDebris();
    }
}
