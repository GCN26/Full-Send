using FMOD;
using TMPro;
using UnityEngine;

public class MoneySpent : MonoBehaviour
{
    public TextMeshProUGUI textDisplay;
    public float lifetime = 1;

    private void Update()
    {
        if(lifetime > 0)
        {
            lifetime -= Time.deltaTime;
            this.transform.position += new Vector3(0, Time.deltaTime, 0);
            textDisplay.alpha = lifetime;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void setText(string text, Color textColor)
    {
        textDisplay.text = text;
        textDisplay.color = textColor;
    }
}
