using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class MissionSelectProcGen : MonoBehaviour
{
    [SerializeField] private RectTransform rootNode;
    //[SerializeField] private MapNode nodePrefab;
    public LineRenderer linePrefab;
    public List<MapNode> nodeList;
    public MapNode[] startingNodes;

    public NodeGenColTest nodeGroupPrefab;
    public NodeGenColTest nodeGroupStart;
    [SerializeField] private Canvas canvas;
    [SerializeField] private LayerMask overlapLayerMask,sideCheckLayerMask;

    void Start()
    {
        GenerateMap();
    }
    private void GenerateMap()
    {
        for (int i = 0; i < 4; i++)
        {
            spawnTile(nodeGroupStart, i);
        }
        foreach (MapNode node in startingNodes)
        {
            node.FindNodeConnections();
        }
        foreach (MapNode node in nodeList)
        {
            if(node.connectedNodes.Count == 0)
            {
                Destroy(node.gameObject);
            }
        }

        //foreach (MapNode node in nodeList)
        //{
        //    node.FindNodeConnections();
        //    foreach (MapNode node2 in node.connectedNodes)
        //    {
        //        LineRenderer newLine = Instantiate(linePrefab);
        //        newLine.SetPosition(0, node.nodePosition);
        //        newLine.SetPosition(1, node2.nodePosition);
        //    }
        //}
    }
    private bool CheckCollisions(NodeGenColTest connectingTo, NodeGenColTest newPiece)
    {
        newPiece.colliderCheck.enabled = false;
        connectingTo.colliderCheck.enabled = false;
        Collider2D[] collisions = Physics2D.OverlapBoxAll(newPiece.colliderCheck.bounds.center, newPiece.colliderCheck.bounds.size,0, overlapLayerMask);
        newPiece.colliderCheck.enabled = true;
        connectingTo.colliderCheck.enabled = true;

        Debug.Log(collisions.Length);
        if(collisions.Length > 0)
        {
            foreach(Collider2D collision in collisions)
            {
                Debug.Log("Name of Col: " + collision.gameObject.name);
            }
        }

        return collisions.Length > 0;
    }
    private void CheckSideCollisions(NodeGenColTest connectingTo)
    {
        Collider2D[] collisions = Physics2D.OverlapBoxAll(connectingTo.colliderCheck.bounds.center, connectingTo.colliderCheck.bounds.size/2, 0, sideCheckLayerMask);
        foreach(Collider2D collision in collisions)
        {
            int index = 0;
            switch (collision.gameObject.name)
            {
                case "EdgeNorth": index = 0; break;
                case "EdgeEast": index = 1; break;
                case "EdgeSouth": index = 2; break;
                case "EdgeWest": index = 3; break;
            }
            NodeGenColTest colGen = collision.GetComponentInParent<NodeGenColTest>();
            colGen.sides[index].inUse = true;
            connectingTo.sides[(index+2)%4].inUse = true;
            connectingTo.sides[(index + 2) % 4].node.availableConnections.Add(colGen.sides[index].node);
            colGen.sides[index].node.availableConnections.Add(connectingTo.sides[(index + 2) % 4].node);
            //LineRenderer newLine = Instantiate(linePrefab);
            //newLine.SetPosition(0, connectingTo.sides[(index + 2) % 4].node.transform.position);
            //newLine.SetPosition(1, colGen.sides[index].node.transform.position);
        }
    }
    public void spawnTile(NodeGenColTest from, int index)
    {
        if (from.sides[index].inUse == false)
        {
            Transform spawnEdge = from.sides[index].edge;
            NodeGenColTest newGroup = Instantiate(nodeGroupPrefab, parent: canvas.transform, position: spawnEdge.transform.position, rotation: Quaternion.identity);
            if (CheckCollisions(nodeGroupStart, newGroup)) Destroy(newGroup.gameObject);
            from.sides[index].inUse = true;
            newGroup.sides[(index + 2) % 4].inUse = true;

            for(int i = 0; i < 4; i++)
            {
                if (!nodeList.Contains(newGroup.sides[i].node)) nodeList.Add(newGroup.sides[i].node);
            }

            CheckSideCollisions(newGroup);
            //NOTE Figure out stuff for limiting size of map
            //if (Mathf.Abs(newGroup.transform.position.x) < 5000 && Mathf.Abs(newGroup.transform.position.y) < 5000)
            //{
            //    for (int j = 0; j < 4; j++)
            //    {
            //        spawnTile(newGroup, j);
            //    }
            //}
        }
    }
}
