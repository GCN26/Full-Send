using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraShake : MonoBehaviour
{
    public static Camera currentCamera;
    public static Vector3 position;
    public static CameraShake instance;

    private void Start()
    {
        instance = this;
        position = transform.position;
        currentCamera = GetComponent<Camera>();

    }
    public void shakeCamera(float magnitude, float duration)
    {
        instance.StartCoroutine(shakeCameraCo(magnitude,duration));
    }
    static IEnumerator shakeCameraCo(float magnitude, float duration)
    {
        while (duration > 0)
        {
            duration -= Time.deltaTime;

            currentCamera.transform.position = new Vector3(Random.Range(-1.0f, 1.0f)*magnitude, Random.Range(-1.0f, 1.0f) * magnitude, 0)+position;

            yield return null;
        }
        currentCamera.transform.position = position;
    }
    public void test(float duration)
    {
        shakeCamera(.3f, duration);
    }
}
