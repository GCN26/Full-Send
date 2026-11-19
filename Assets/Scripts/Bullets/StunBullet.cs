using UnityEngine;

public class StunBullet : MonoBehaviour
{
    public BulletScript bulletScript;
    public float stunTime;
    public StunAOE stunAOE;
    public float sizeAOE;

    void Start()
    {
        bulletScript.hitFunc += spawnAOE;
    }

    public void spawnAOE()
    {
        StunAOE stun = Instantiate(stunAOE,this.transform.position,Quaternion.identity);
        stun.stunTime = stunTime;
        stun.sizeAOE = sizeAOE;
        stun.transform.localScale *= sizeAOE;
    }
}
