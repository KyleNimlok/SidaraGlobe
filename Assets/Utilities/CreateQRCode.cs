using UnityEngine;
using UnityEngine.UI;
using ZXing;
using ZXing.QrCode;

public class CreateQRCode : MonoBehaviour
{
    [SerializeField] private string URL;
    [SerializeField] private RawImage qrTarget;
    [SerializeField] private Color32 backgroundColor = new Color32(0,0,0,0);
    [SerializeField] private Color32 foregroundColor = new Color32(255,255,255,255);

    private void Start()
    {
        if (string.IsNullOrEmpty(URL))
            return;
        
        GetQRCode(qrTarget);
    }

    public void GetQRCode(RawImage targetImage)
    {
        Texture2D texture = generateQR(URL);
        targetImage.texture = texture;
    }

    private static Color32[] Encode(string textForEncoding, int width, int height)
    {
        BarcodeWriter writer = new BarcodeWriter
        {
            Format = BarcodeFormat.QR_CODE,
            Options = new QrCodeEncodingOptions
            {
                Height = height,
                Width = width
            }
        };
        return writer.Write(textForEncoding);
    }

    private Texture2D generateQR(string text)
    {
        Texture2D encoded = new Texture2D(256, 256, TextureFormat.RGBA32, false);
        encoded.filterMode = FilterMode.Point;
        Color32[] color32 = Encode(text, encoded.width, encoded.height);
        for (int i = 0; i < color32.Length; i++)
        {
            if (color32[i].r == 255) // white is background from the generator
            {
                color32[i] = backgroundColor;
            }
            else
            {
                color32[i] = foregroundColor;
            }
        }
        encoded.SetPixels32(color32);
        encoded.Apply();
        return encoded;
    }
}
