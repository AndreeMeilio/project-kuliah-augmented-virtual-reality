using UnityEngine;
using UnityEngine.XR.ARFoundation;
using System.Collections.Generic;

public class FilterSwitcher : MonoBehaviour
{
    private ARFaceManager faceManager;
    private ARFace currentFace;

    public string[] filterNames = { 
        "FilterHat", 
        "FilterHorn", 
        "FilterCatEar", 
        "FilterCrazyEyes" 
    };

    public int index = 0;

    void Start()
    {
	Debug.Log("Start is running!");
        faceManager = FindObjectOfType<ARFaceManager>();
        faceManager.facesChanged += OnFaceChanged;
    }

    void OnFaceChanged(ARFacesChangedEventArgs e)
    {
	Debug.Log("Face is Changed");
        if (e.added.Count > 0)
        {
            currentFace = e.added[0];
            SelectFilter(index);
        }
    }

    public void Next()
    {
        index = (index + 1) % filterNames.Length;
        SelectFilter(index);
    }

    public void Prev()
    {
        index--;
        if (index < 0) index = filterNames.Length - 1;
        SelectFilter(index);
    }

    public void SelectFilter(int i)
    {
	index = i;
        if (currentFace == null) return;

        for (int x = 0; x < filterNames.Length; x++)
        {
            var f = currentFace.transform.Find(filterNames[x]);
            if (f != null) f.gameObject.SetActive(x == i);
        }
    }
}
