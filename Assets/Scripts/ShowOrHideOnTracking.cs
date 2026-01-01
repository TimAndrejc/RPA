using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections.Generic;

public class ShowOrHideOnTracking : MonoBehaviour
{
    public ARTrackedImageManager imageManager;

    [System.Serializable]
    public class TrackedObject
    {
        public string imageName;
        public GameObject targetObject;

        [HideInInspector] public bool hasBeenSeen = false;
    }

    public List<TrackedObject> trackedObjects = new();

    private void OnEnable()
    {
        imageManager.trackedImagesChanged += OnChanged;
        Debug.Log("👁 AR Image Tracking ENABLED");
    }

    private void OnDisable()
    {
        imageManager.trackedImagesChanged -= OnChanged;
        Debug.Log("👁 AR Image Tracking DISABLED");
    }

    private void OnChanged(ARTrackedImagesChangedEventArgs args)
    {
        foreach (var tracked in args.added)
        {
            UpdateTrackedImage(tracked);
        }

        foreach (var tracked in args.updated)
        {
            UpdateTrackedImage(tracked);
        }
    }

    private void UpdateTrackedImage(ARTrackedImage trackedImage)
    {
        string name = trackedImage.referenceImage.name;
        TrackingState state = trackedImage.trackingState;

        foreach (var entry in trackedObjects)
        {
            if (entry.imageName == name)
            {
                if (state != TrackingState.None)
                {
                    entry.targetObject.transform.SetPositionAndRotation(
                        trackedImage.transform.position,
                        trackedImage.transform.rotation
                    );

                    if (!entry.targetObject.activeSelf)
                    {
                        Debug.Log($"👀 MATCH FOUND → {name} | SetActive = TRUE");
                        entry.targetObject.SetActive(true);
                    }

                    entry.hasBeenSeen = true;
                }
                else
                {
                    Debug.Log($"⚠ LOST TRACKING → {name} (Keeping last position)");
                }
            }
        }
    }
}
