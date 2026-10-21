using UnityEngine;

public class BuildModeGrid : MonoBehaviour
{
    //Currently this only works with mouse input
    //Controller input should be implemented as well
    //Use mouse reticle
    public Vector2Int position;
    public bool hovering;
    public PlayerMovement player;
    public PlayerBuildMode mainScript;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerMovement>();
        position = new((int)transform.position.x, (int)transform.position.y);
    }
    public void funcClick()
    {
        mainScript.placeTurret(mainScript.currentSelection, position);
        hovering = false;
    }
    private void OnMouseEnter()
    {
        hovering = true;
    }
    private void OnMouseExit()
    {
        hovering = false;
    }
}
