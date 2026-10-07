using UnityEngine;

public class NodeGenColTest : MonoBehaviour
{
    [System.Serializable]
    public class tileSide
    {
        public string direction;
        public MapNode node;
        public Transform edge;
        public bool inUse;
    }

    public int spawnId;
    public int typeId;
    public Collider2D colliderCheck;
    // 0 = N, 1 = E, 2 = S, 3 = W
    public tileSide[] sides;
    public MapNode[] allNodes;

    private void Start()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        //if(collision.GetComponent<NodeGenColTest>().spawnId > spawnId) Destroy(collision.gameObject.transform.parent.gameObject);
    }
}
