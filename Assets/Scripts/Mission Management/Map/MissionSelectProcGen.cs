using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using static MissionLoader;

public class MissionSelectProcGen : MonoBehaviour
{
    [SerializeField] private RectTransform rootNode;
    //[SerializeField] private MapNode nodePrefab;
    public MapLine linePrefab;
    public List<MapNode> nodeList;
    public List<bool> nodeActiveStates;
    public MapNode[] startingNodes;
    [SerializeField] private GameObject[] startingLines;

    public NodeGenCol[] nodeGroupPrefabs;
    public NodeGenCol nodeGroupStart;
    [SerializeField] private LayerMask overlapLayerMask,sideCheckLayerMask;
    [SerializeField] private int idLimit = 5;
    public int currentNodeId;
    [SerializeField] private int seed;

    //Hud stuff
    public MissionLoader missionLoader;
    public Camera cam;
    public GameObject panel;
    [SerializeField] private TextMeshProUGUI seedText;

    public float camXOffset;
    public MapNode selectedNode;
    private Vector3 cameraTarget = new(0,0,-10);
    [SerializeField] private float vectorLerpSpeed = .05f;

    public Sprite[] iconSprites;

    void Start()
    {
        nodeActiveStates = GlobalBlackboard.savedActiveStates;
        missionLoader = GetComponent<MissionLoader>();
        seed = GlobalBlackboard.seed;
        GenerateMap(seed);
        seedText.text = "Seed: " + seed.ToString();
    }
    private void Update()
    {
        if(((Vector2)cameraTarget - (Vector2)cam.transform.position).sqrMagnitude > Mathf.Epsilon)
        {
            cam.transform.position = Vector3.Lerp(cam.transform.position, cameraTarget, Time.timeScale*vectorLerpSpeed);
        }
        else
        {
            cam.transform.position = cameraTarget;
        }
    }
    private void GenerateMap(int seed = 1)
    {
        //Sets seed to specified seed
        Random.InitState(seed);
        Debug.Log(seed);

        //Reset Node List
        nodeList.Clear();
        for (int i = 0; i < startingNodes.Length; i++)
        {
            nodeList.Add(startingNodes[i]);
        }
        currentNodeId = 2;

        for (int i = 0; i < 4; i++)
        {
            spawnTile(nodeGroupStart, i,0);
        }
        foreach (MapNode node in startingNodes)
        {
            node.FindNodeConnections();
        }
        foreach (MapNode node in nodeList)
        {
            if (node.connectedNodes.Count == 0)
            {
                Destroy(node.gameObject);
                if(node.starter) Destroy(startingLines[node.nodeId]);
            }
        }
        //nodeList = nodeList.Where(x => x != null).ToList();
        for(int i = nodeList.Count - 1; i >= 0; i--)
        {
            if (nodeList[i] == null)
            {
                nodeList.RemoveAt(i);
                nodeActiveStates.RemoveAt(i);
            }
        }

        //With connections done, we unparent all nodes from tiles
        foreach(MapNode node in nodeList)
        {
            node.transform.parent = this.transform;
            nodeActiveStates.Add(node.active);
        }
        NodeGenCol[] tiles = FindObjectsByType<NodeGenCol>(sortMode:FindObjectsSortMode.None);
        foreach(NodeGenCol tile in tiles)
        {
            Destroy(tile.gameObject);
        }
        
        if(GlobalBlackboard.savedActiveStates.Count > 0)
        {
            //Returned from mission - regenerate progress
            for(int i = 0; i < nodeList.Count; i++)
            {
                nodeList[i].active = GlobalBlackboard.savedActiveStates[i];
            }

        }
        else
        {
            GlobalBlackboard.savedActiveStates = nodeActiveStates;
        }

        foreach (MapNode node in nodeList)
        {
            //Debug.Log(node.nodeId);
            node.buttonSelf.interactable = node.starter || node.active || node.checkIfProgressReachesNode();
        }
    }
    private bool CheckCollisions(NodeGenCol connectingTo, NodeGenCol newPiece)
    {
        newPiece.colliderCheck.enabled = false;
        connectingTo.colliderCheck.enabled = false;
        Collider2D[] collisions = Physics2D.OverlapBoxAll(newPiece.colliderCheck.bounds.center, newPiece.colliderCheck.bounds.size,0, overlapLayerMask);
        newPiece.colliderCheck.enabled = true;
        connectingTo.colliderCheck.enabled = true;

        //Debug.Log(collisions.Length);
        if(collisions.Length > 0)
        {
            //foreach(Collider2D collision in collisions)
            //{
            //    Debug.Log("Name of Col: " + collision.gameObject.name);
            //}
        }

        return collisions.Length > 0;
    }
    private void CheckSideCollisions(NodeGenCol connectingTo)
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
            NodeGenCol colGen = collision.GetComponentInParent<NodeGenCol>();
            colGen.sides[index].inUse = true;
            connectingTo.sides[(index+2)%4].inUse = true;
            connectingTo.sides[(index + 2) % 4].node.availableConnections.Add(colGen.sides[index].node);
            colGen.sides[index].node.availableConnections.Add(connectingTo.sides[(index + 2) % 4].node);
            //LineRenderer newLine = Instantiate(linePrefab);
            //newLine.SetPosition(0, connectingTo.sides[(index + 2) % 4].node.transform.position);
            //newLine.SetPosition(1, colGen.sides[index].node.transform.position);
        }
    }
    public void spawnTile(NodeGenCol from, int index, int id)
    {
        if (from.sides[index].inUse == false)
        {
            Transform spawnEdge = from.sides[index].edge;
            NodeGenCol newGroup = Instantiate(nodeGroupPrefabs[Random.Range(0,nodeGroupPrefabs.Length)], parent:this.transform, position: spawnEdge.transform.position, rotation: Quaternion.identity);
            bool checkCol = CheckCollisions(from, newGroup);
            for (int i = 0; i < newGroup.allNodes.Length; i++)
            {
                if (!nodeList.Contains(newGroup.allNodes[i])) nodeList.Add(newGroup.allNodes[i]);
            }
            if (checkCol)
            {
                for (int i = 0; i < newGroup.allNodes.Length; i++)
                {
                    if (nodeList.Contains(newGroup.allNodes[i])) nodeList.Remove(newGroup.allNodes[i]);
                }
                Destroy(newGroup.gameObject);
                return;
            }
            from.sides[index].inUse = true;
            newGroup.sides[(index + 2) % 4].inUse = true;
            newGroup.spawnId = id + 1;


            CheckSideCollisions(newGroup);
            //NOTE Figure out stuff for limiting size of map
            if (newGroup.spawnId < idLimit && !checkCol)
            {
                for (int j = 0; j < 4; j++)
                {
                    if(!newGroup.sides[j].inUse) spawnTile(newGroup, j,id+1);
                }
            }
        }
    }
    public void openMenu(MapNode node)
    {
        if(selectedNode != null) selectedNode.transform.localScale = selectedNode.transform.localScale / 1.5f;
        selectedNode = node;
        selectedNode.transform.localScale = selectedNode.transform.localScale * 1.5f;

        camXOffset = 10.5f;
        panel.SetActive(true);
        missionLoader.selectMission(node.missionId);
        cameraTarget = new Vector3(node.nodePosition.x,node.nodePosition.y,-10) + new Vector3(camXOffset,0,0);
    }
    public void closeMenu()
    {
        if (selectedNode != null) selectedNode.transform.localScale = selectedNode.transform.localScale / 1.5f;
        selectedNode = null;
        panel.SetActive(false);
        cameraTarget = new Vector3(0, 0, -10);
    }
}
