using UnityEngine;

public class DebrisScript : MonoBehaviour
{
    [SerializeField]
    private Rigidbody2D rb;
    [SerializeField]
    private float startingAngle;
    [SerializeField]
    private float speed;

    void Start()
    {
        launchDebris();
    }
    private void launchDebris()
    {
        rb.AddForce(new Vector2(Mathf.Sin(startingAngle)*-1, Mathf.Cos(startingAngle))*speed,ForceMode2D.Impulse);
    }
}
