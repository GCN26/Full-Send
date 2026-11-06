using System.Collections;
using UnityEngine;

public class ScreenTransition : MonoBehaviour
{
    [SerializeField] private RectTransform rect;
    [SerializeField] private float maxWidth,maxHeight;
    [SerializeField] private float speed = 1;
    [SerializeField] private MissionManager manager;
    public bool swipe;
    public bool openMenu;
    private float timer;

    private void OnEnable()
    {
        swipe = true;
    }
    private void Update()
    {
        if (swipe) swipeOn();
        else swipeOff();
    }
    public void swipeOn()
    {
        rect.transform.position = new Vector3(0, maxHeight /2 , 0);
        rect.pivot = new Vector2(0, 0.5f);
        timer += Time.unscaledDeltaTime * speed;
        timer = Mathf.Min(1.5f, timer);
        rect.sizeDelta = new Vector2(timer * maxWidth, maxHeight*4);

        if(timer == 1.5)
        {
            openMenu = !openMenu;
            manager.safeAreaFunc(openMenu);
            swipe = false;
        }
    }
    public void swipeOff()
    {
        rect.transform.position = new Vector3(maxWidth, maxHeight/2, 0);
        rect.pivot = new Vector2(1, 0.5f);
        timer -= Time.unscaledDeltaTime * speed;
        timer = Mathf.Max(0, timer);
        rect.sizeDelta = new Vector2(timer * maxWidth, maxHeight);

        if(timer == 0)
        {
            this.gameObject.SetActive(false);
        }
    }
}
