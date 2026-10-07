using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class MapNode : MonoBehaviour
{
    public Vector2 nodePosition;
    public int noOfConnections;
    public int maxConnections;
    public List<MapNode> availableConnections;
    public List<MapNode> connectedNodes;
    [SerializeField] private MissionSelectProcGen manager;

    void Start()
    {
        manager = GameObject.FindFirstObjectByType<MissionSelectProcGen>();
        nodePosition = transform.position;
    }
    public void FindNodeConnections()
    {
        if(manager == null) manager = GameObject.FindFirstObjectByType<MissionSelectProcGen>();
        if (noOfConnections < maxConnections)
        {
            for (int i = 0; i < Random.Range(1, maxConnections); i++)
            {
                if (availableConnections.Count > 0)
                {
                    int rand = Random.Range(0, availableConnections.Count);
                    //Debug.Log("Node: " + this.gameObject.name + ", Rand: " + rand);
                    MapNode currentNode = availableConnections[rand];
                    if (currentNode.noOfConnections < currentNode.maxConnections)
                    {
                        connectedNodes.Add(currentNode);
                        currentNode.connectedNodes.Add(this);
                        if (currentNode.availableConnections.Contains(this)) currentNode.availableConnections.Remove(this);
                        currentNode.noOfConnections++;
                        availableConnections.Remove(currentNode);
                        noOfConnections++;
                        LineRenderer newLine = Instantiate(manager.linePrefab);
                        newLine.SetPosition(0, transform.position);
                        newLine.SetPosition(1, currentNode.transform.position);
                        currentNode.FindNodeConnections();
                    }
                }
            }
        }
    }
}
