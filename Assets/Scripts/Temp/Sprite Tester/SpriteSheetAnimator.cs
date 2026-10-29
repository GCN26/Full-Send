using System.IO;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

public class SpriteSheetAnimator : MonoBehaviour
{
    public CreateAnimate animate;

    public int numberOfFrames = 1;
    public float pixelsPerUnit =32;
    public int animFPS = 1;

    public float translateX, translateY, angleZ;

    public string filePath;

    public Sprite[] sprites;

    public TMP_InputField filePathInput, fpsInput, frameCountInput, ppuInput, xInput, yInput, zInput;
    byte[] returnByteArrayFromSlot(string line)
    {
        if (line != null)
        {
            string[] imgStringArr = line.Split('%');
            byte[] imgBytes = imgStringArr.Select(byte.Parse).ToArray();
            return imgBytes;
        }
        return null;
    }
    void uploadSprite(string imgBytes, int animIndex)
    {
        byte[] imageData = returnByteArrayFromSlot(imgBytes);
        Texture2D texture = new(2, 2);
        if (!texture.LoadImage(imageData))
        {
            Debug.LogError("Image cannot be loaded.");
            animate.spriteList.Clear();
            return;
        }


        float spriteW = texture.width;
        float spriteH = texture.height;
        texture.filterMode = FilterMode.Point;

        sprites = new Sprite[numberOfFrames];
        Vector2 spritePivot = new(.5f, .5f);
        for (int i = 0; i < numberOfFrames; i++)
        {
            if (pixelsPerUnit <= 0) pixelsPerUnit = 1;
            sprites[i] = Sprite.Create(texture, new((spriteW / numberOfFrames * i), 0, spriteW / numberOfFrames, spriteH), spritePivot, pixelsPerUnit);
        }

        animate.spriteList.Clear();
        animate.loopcoutner = 0;
        for (int i = 0; i < sprites.Length; i++)
        {
            animate.spriteList.Add(sprites[i]);
        }
        animate.animSpeedFPS = animFPS;
    }
    public void getPath()
    {
        //Requires all variables

        filePath = filePathInput.text;
        pixelsPerUnit = Mathf.Max(1,int.Parse(ppuInput.text));
        animFPS = Mathf.Max(1, int.Parse(fpsInput.text));
        numberOfFrames = Mathf.Max(1, int.Parse(frameCountInput.text));

        //If the path has been selected correctly, read the bytes of the image, combine them, and convert to a string.
        string imageData = string.Join('%', File.ReadAllBytes(filePath));


        //Change display sprite to the selected.
        uploadSprite(imageData, 0);
    }
    public void moveObject()
    {
        translateX = 0;
        translateY = 0;
        angleZ = 0;

        if(xInput.text != "") translateX = float.Parse(xInput.text);
        if (yInput.text != "") translateY = float.Parse(yInput.text);
        if (zInput.text != "") angleZ = float.Parse(zInput.text);

        animate.gameObject.transform.position = new Vector3(translateX, translateY, 0);
        animate.gameObject.transform.eulerAngles = new Vector3(0, 0, angleZ);
    }
}
