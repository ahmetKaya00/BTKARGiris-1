using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LampUI : MonoBehaviour
{
    public Renderer targetRenderer;
    Color[] colors = { Color.white, Color.yellow, Color.magenta, Color.red, Color.green };
    int i;

    public void NextColor()
    {
        i = (i + 1) % colors.Length;
        targetRenderer.material.color = colors[i];
    }
    public void Buy()
    {
        Debug.Log("Satın alma işlemi başlatıldı.");
    }
}
