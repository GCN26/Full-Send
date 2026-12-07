using UnityEngine;

public class TempLaunchScript : MonoBehaviour
{
    public PlayerBuildMode buildMode;
    public PlayerMovement playerMove;
    public ShopHandler menu;
    public MissionManager missionManager;
    public void launchMission()
    {
        playerMove.switchToAttackMode(new UnityEngine.InputSystem.InputAction.CallbackContext());
        menu.menu.cancelTurretPlacement();
        menu.placing = false;
        //missionManager.closeSafeAreaMenu();
        missionManager.safeAreaFunc(false);
        this.gameObject.SetActive(false);
        missionManager.startNextWave();

        //Screen transition and background?
    }
}
