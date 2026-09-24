using System.Linq;
using UnityEngine;

public class BulletKillScript : MonoBehaviour
{
    [SerializeField]
    private string[] KillTagList;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (KillTagList.Contains(collision.tag))
        {
            Destroy(collision.gameObject);
        }
    }
}
