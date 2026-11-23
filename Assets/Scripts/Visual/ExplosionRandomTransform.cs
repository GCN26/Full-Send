using UnityEngine;

public class ExplosionRandomTransform : MonoBehaviour
{
    public SpriteRenderer renAndStimpy;

    private void Start()
    {
        int randX = Random.Range(0, 2);
        int randY = Random.Range(0, 2);

        int randZ = Random.Range(0, 4);

        if (randX == 0) renAndStimpy.flipX = false;
        else renAndStimpy.flipX =true;

        if(randY == 0) renAndStimpy.flipY = false;
        else renAndStimpy.flipY =true;
        
        transform.eulerAngles = new Vector3(0, 0, randZ * 90);
    }
}
