using UnityEngine;

public class ShipExplode : MonoBehaviour
{
    private float timer;
    public float timeToDelete = 1f;
    public Vector3 scaleVec;

    private void OnEnable()
    {
        transform.localScale = scaleVec;
    }
    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= timeToDelete)
        {
            Destroy(gameObject);
        }
    }
}
