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
    //private void OnMouseOver()
    //{
    //    if (!hovering)
    //    {
    //        hovering = true;
    //    }
    //}
    //private void OnMouseExit()
    //{
    //    hovering = false;
    //}
    public void OnReticleTrigger()
    {
        //Currently linked in the player script for spacebar fire func
        //Was on mouse down
        if(mainScript.enabled) funcClick();
    }
    private void funcClick()
    {
        Debug.Log("Click at " + position);
        mainScript.placeTurret(mainScript.currentSelection, position);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Reticle"))
        {
            hovering = true;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Reticle"))
        {
            hovering = false;
        }
    }
}
