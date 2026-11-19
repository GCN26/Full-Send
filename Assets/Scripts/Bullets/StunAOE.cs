using UnityEngine;

public class StunAOE : MonoBehaviour
{
    public float stunTime = 1;
    public BulletScript.bulletTeam team;
    public float sizeAOE;

    public void setVars(float time, BulletScript.bulletTeam team)
    {
        stunTime = time;
        this.team = team;
    }
}
