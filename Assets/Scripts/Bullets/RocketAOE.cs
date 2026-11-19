using UnityEngine;
using FMODUnity;

public class RocketAOE : MonoBehaviour
{
    public float sizeAOE = 1;
    public BulletScript bulletScript;
    public SplashDamage splashPrefab;
    public int damage;
    [SerializeField] private EventReference sounds;

    private void Start()
    {
        bulletScript.hitFunc += Explode;
    }
    public void Explode()
    {
        SplashDamage splash = Instantiate(splashPrefab);
        if (bulletScript.team == BulletScript.bulletTeam.Enemy) splash.trueIfHitsAlly = true;
        else splash.trueIfHitsAlly = false;
        splash.damage = damage;
        splash.transform.localScale = new Vector3(sizeAOE, sizeAOE, 1);
        splash.transform.position = this.transform.position;
        FMODSFXManager.instance.PlayOneShot(sounds, transform.position);
        CameraShake.instance.shakeCamera(0.7f, 0.2f);
    }
}
