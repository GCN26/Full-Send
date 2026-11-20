using UnityEngine;

public class ScrapPickup : MonoBehaviour
{
    public int scrapCount;
    private readonly int minScrap = 15;
    private readonly int maxScrap = 45;
    public Sprite[] scrapSprites;
    private SpriteRenderer srenderer;
    public PlayerMovement player;
    private float drawSpeed = 0.1125f;
    private float timer = 0;
    private float playerDist = 3;

    public float moveSpeed = 0.5f;

    void Start()
    {
        srenderer = GetComponent<SpriteRenderer>();
        srenderer.sprite = scrapSprites[Random.Range(0,scrapSprites.Length)];
        scrapCount = Random.Range(minScrap, maxScrap+1);
        player = GlobalBlackboard.blackboard.playerObject;
        if(player == null)
        {
            player = FindFirstObjectByType<PlayerMovement>();
        }
    }
    private void Update()
    {
        transform.position += new Vector3(-1, 0, 0) * Time.deltaTime * moveSpeed;
        if (player != null)
        {
            if (Vector3.Distance(transform.position, player.transform.position) <= playerDist)
            {

                timer += Time.deltaTime * drawSpeed;
                transform.position = Vector3.Lerp(transform.position, player.transform.position, timer);
            }
            else
            {
                foreach(GameObject harvester in GlobalBlackboard.blackboard.harvesters)
                {
                    if (Vector3.Distance(transform.position, harvester.transform.position) <= playerDist)
                    {
                        TurretHarvester h = harvester.GetComponent<TurretHarvester>();
                        if (h.pickupCheck())
                        {
                            timer += Time.deltaTime * drawSpeed;
                            transform.position = Vector3.Lerp(transform.position, harvester.transform.position, timer);
                        }
                    }
                }
            }
        }
        else
        {
            player = GlobalBlackboard.blackboard.playerObject;
            Debug.Log("No player!");
        }
    }
    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            playerPickup();
        }
        if(col.CompareTag("Turret"))
        {
            TurretHarvester aHarvester = null;
            try
            {
                aHarvester = col.GetComponent<TurretHarvester>();
                if (aHarvester.pickupCheck())
                {
                    aHarvester.pickupScrap(scrapCount);
                    Destroy(gameObject);
                }
            }
            catch
            {
                Debug.LogWarning("Turret is not a harvester!");
            }
        }
    }
    private void playerPickup()
    {
        GlobalBlackboard.blackboard.getScrap(scrapCount);
        //Play sound here!
        Destroy(gameObject);
    }
}
