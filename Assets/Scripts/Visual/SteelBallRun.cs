using UnityEngine;

public class SteelBallRun : MonoBehaviour
{
    public float speed = 1;
    void Update()
    {
        transform.localEulerAngles -= new Vector3(0, 0, 10) * Time.deltaTime*speed;
    }
}
