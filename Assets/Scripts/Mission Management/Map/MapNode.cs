using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MapNode : MonoBehaviour
{
    public int nodeId;
    public int missionId;
    public Vector2 nodePosition;
    public int noOfConnections;
    public int minConnections,maxConnections;
    public List<MapNode> availableConnections;
    public List<MapNode> connectedNodes;
    public List<MapLine> connectedLines;
    [SerializeField] private MissionSelectProcGen manager;
    [SerializeField] private Image nodeImage;
    public bool active;
    public bool starter;
    public Button buttonSelf;

    void Start()
    {
        manager = FindFirstObjectByType<MissionSelectProcGen>();
        missionId = Random.Range(0, MissionLoader.mis.missions.Length);
        nodePosition = transform.position;
        if (missionId != -1)
        {
            nodeImage.sprite = manager.iconSprites[MissionLoader.mis.missions[missionId].faction];
        }
    }
    public void clickOnMe()
    {
        if (manager.selectedNode == this)
        {
            manager.closeMenu();
        }
        else
        {
            manager.openMenu(this);
            GlobalBlackboard.savedId = nodeId;
            GlobalBlackboard.savedActiveStates = manager.nodeActiveStates;
        }
    }
    public void FindNodeConnections()
    {
        if(manager == null) manager = GameObject.FindFirstObjectByType<MissionSelectProcGen>();
        if (noOfConnections < maxConnections)
        {
            for (int i = 0; i < Random.Range(minConnections, maxConnections); i++)
            {
                if (availableConnections.Count > 0)
                {
                    int rand = Random.Range(0, availableConnections.Count);
                    //Debug.Log("Node: " + this.gameObject.name + ", Rand: " + rand);
                    MapNode currentNode = availableConnections[rand];
                    if (currentNode.noOfConnections < currentNode.maxConnections)
                    {
                        connectedNodes.Add(currentNode);
                        if(!currentNode.starter && currentNode.nodeId == 0) currentNode.nodeId = manager.currentNodeId;
                        currentNode.transform.SetSiblingIndex(currentNode.nodeId);
                        manager.currentNodeId++;
                        currentNode.gameObject.name = currentNode.nodeId.ToString();
                        currentNode.connectedNodes.Add(this);
                        if (currentNode.availableConnections.Contains(this)) currentNode.availableConnections.Remove(this);
                        currentNode.noOfConnections++;
                        availableConnections.Remove(currentNode);
                        noOfConnections++;

                        //Create line between nodes and save information about it
                        MapLine newLine = Instantiate(manager.linePrefab);
                        newLine.node1 = this;
                        newLine.node2 = currentNode;
                        newLine.gameObject.name = "Line " + nodeId + " -> " + currentNode.nodeId;

                        newLine.lineRenderer.SetPosition(0, transform.position);
                        newLine.lineRenderer.SetPosition(1, currentNode.transform.position);

                        //newLine.transform.parent = this.transform;
                        connectedLines.Add(newLine);

                        currentNode.FindNodeConnections();
                    }
                }
            }
        }
    }

    public bool checkIfProgressReachesNode()
    {
        foreach(MapNode otherNode in connectedNodes)
        {
            if (otherNode.active)
            {
                Debug.Log("Node #" + nodeId + " can be reached");
                return true;
            }
        }
        return false;
    }
}
