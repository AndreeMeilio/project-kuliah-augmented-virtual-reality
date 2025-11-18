using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class MoodDetector : MonoBehaviour
{
    public enum Mood
    {
        Neutral,
        FaceDetected,
        NoFace
    }

    public Mood currentMood = Mood.Neutral;

    private ARFace arFace;

    void Start()
    {
        arFace = GetComponent<ARFace>();

        if (arFace == null)
        {
            Debug.LogError("MoodDetector requires ARFace component on the same GameObject.");
        }
    }

    void Update()
    {
        if (arFace == null) return;

        // Android ARCore only supports tracking state
        if (arFace.trackingState == TrackingState.Tracking)
        {
            currentMood = Mood.FaceDetected;
        }
        else
        {
            currentMood = Mood.NoFace;
        }
    }
}
