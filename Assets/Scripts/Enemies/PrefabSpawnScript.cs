using UnityEngine;

public class PrefabSpawnScript : MonoBehaviour
{
    private void OnEnable()
    {
        this.transform.DetachChildren();
        Destroy(this.gameObject);
    }
}
