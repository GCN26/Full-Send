using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public AudioSource musicMain, musicEnemy;
    public float musicVol = 0.5f;
    public int enemyCount;
    public double loopPoint;

    private void Start()
    {
        musicMain.Play();
        musicEnemy.Play();
    }
    private void Update()
    {
        enemyCount = GlobalBlackboard.blackboard.enemies.Count;

        musicMain.volume = musicVol;

        if(enemyCount > 0) musicEnemy.volume = musicVol;
        else musicEnemy.volume = 0;

        musicEnemy.time = musicMain.time;
    }
}
