using UnityEngine;

public class ShipExplode : MonoBehaviour
{
    private float timer;
    public float timeToDelete = 1f;
    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= timeToDelete)
        {
            Destroy(gameObject);
        }
    }
}
