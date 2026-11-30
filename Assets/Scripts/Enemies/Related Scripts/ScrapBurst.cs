using UnityEngine;

public class ScrapBurst : MonoBehaviour
{
    private Rigidbody2D rb;
    public Vector2 direction;
    public float speed = 1;
    public float dampening = 0.6f;
    public ScrapPickup pickup;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        shootScrap(direction, dampening);
    }

    public void shootScrap(Vector2 direction,float damp = 1)
    {
        rb.linearDamping = damp;
        rb.AddForce(direction * speed * Random.Range(1,4));
        rb.transform.eulerAngles = new Vector3(0, 0, Random.Range(0, 359));
    }
}
