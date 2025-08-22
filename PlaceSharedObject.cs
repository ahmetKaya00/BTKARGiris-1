using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class PlaceSharedObject : MonoBehaviour
{
    public ARRaycastManager raycastManager;
    public ARAnchorManager anchorManager;
    public GameObject prefab;
    private ARAnchor placedAnchor;
    static List<ARRaycastHit> hits = new();

    void Update()
    {
        if (Input.touchCount > 0)
        {
            var touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                if (raycastManager.Raycast(touch.position, hits, TrackableType.PlaneWithinPolygon))
                {
                    var hitPose = hits[0].pose;
                    if (placedAnchor == null)
                    {
                        placedAnchor = anchorManager.AddAnchor(hitPose);
                        if (placedAnchor != null)
                        {
                            Instantiate(prefab, placedAnchor.transform);
                        }
                    }
                }
            }
        }
    }
}
