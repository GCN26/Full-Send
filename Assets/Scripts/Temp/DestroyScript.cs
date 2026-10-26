using UnityEngine;

public class DestroyScript : MonoBehaviour
{
    public float destroyAfter;
    private float timer;
    void Update()
    {
        timer += Time.deltaTime;
        if(timer > destroyAfter)
        {
            Destroy(gameObject);
        }
    }
}
