using UnityEngine;

public class BuildModeGrid : MonoBehaviour
{
    //Currently this only works with mouse input
    //Controller input should be implemented as well
    //Use mouse reticle
    public Vector2 position;
    private bool hovering;
    public PlayerMovement player;
    public PlayerBuildMode mainScript;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerMovement>();
        position = new(transform.position.x, transform.position.y);
    }
    private void OnMouseOver()
    {
        if (!hovering)
        {
            hovering = true;
        }
    }
    private void OnMouseExit()
    {
        hovering = false;
    }
    private void OnMouseDown()
    {
        if(mainScript.enabled) funcClick();
    }
    private void funcClick()
    {
        Debug.Log("Click at " + position);
        mainScript.placeEscort(PlayerBuildMode.EscortTypes.Turret,position);
    }
}
