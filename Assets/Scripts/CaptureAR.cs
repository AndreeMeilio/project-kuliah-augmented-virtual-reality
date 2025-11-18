using UnityEngine;
using System.Collections;
using System.IO;

public class CaptureAR : MonoBehaviour
{
    public void CaptureScreen()
    {
        StartCoroutine(CaptureRoutine());
    }

    private IEnumerator CaptureRoutine()
    {
        yield return new WaitForEndOfFrame();

        Texture2D screenImage = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
        screenImage.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0);
        screenImage.Apply();

        byte[] imageBytes = screenImage.EncodeToPNG();

        string timestamp = System.DateTime.Now.ToString("yyyyMMdd_HHmmss");
        string filename = "AR_Capture_" + timestamp + ".png";

        string path = Path.Combine(Application.persistentDataPath, filename);
        File.WriteAllBytes(path, imageBytes);

        Debug.Log("Screenshot saved to: " + path);
    }
}
