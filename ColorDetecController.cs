using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ColorDetecController : MonoBehaviour
{
    public Text statusText;
    ARCameraManager camMnr;
    Texture2D workTex;

    void Awake()
    {
        camMnr = FindObjectOfType<ARCameraManager>();
    }

    void Update()
    {
        if (camMnr == null) return;

        if (!camMnr.TryAcquireLatestCpuImage(out XRCpuImage image))
        {
            return;
        }

        var conv = new XRCpuImage.ConversionParams
        {
            inputRect = new RectInt(0, 0, image.width, image.height),
            outputDimensions = new Vector2Int(160, 120),
            outputFormat = TextureFormat.RGB24,
            transformation = XRCpuImage.Transformation.MirrorY
        };

        int size = image.GetConvertedDataSize(conv);

        var buffer = new NativeArray<byte>(size, Allocator.Temp);

        image.Convert(conv, buffer);
        image.Dispose();

        if (workTex == null || workTex.width != conv.outputDimensions.x || workTex.height != conv.outputDimensions.y)
        {
            workTex = new Texture2D(conv.outputDimensions.x, conv.outputDimensions.y, conv.outputFormat, false);
        }
        workTex.LoadRawTextureData(buffer);
        workTex.Apply();

        buffer.Dispose();

        var pixels = workTex.GetPixels32();

        int redCount = 0;

        for (int i = 0; i < pixels.Length; i += 50)
        {
            var c = pixels[i];
            if (c.r > 150 && c.g < 100 && c.b < 100) redCount++;
        }
        statusText.text = (redCount > 20) ? "Kırmızı Görüldü" : "Kırmızı yok kamerayı farklı yönlerde gezdir";
    }
}
