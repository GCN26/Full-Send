using UnityEngine;

public class TempLaunchScript : MonoBehaviour
{
    public PlayerBuildMode buildMode;
    public PlayerMovement playerMove;
    public TurretMenu menu;
    public MissionManager missionManager;
    public void launchMission()
    {
        playerMove.switchToAttackMode(new UnityEngine.InputSystem.InputAction.CallbackContext());
        menu.thisMenu.SetActive(false);
        this.gameObject.SetActive(false);
        missionManager.startNextWave();

        //Screen transition and background?
    }
}
