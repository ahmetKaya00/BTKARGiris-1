using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class PlaceText : MonoBehaviour
{
    public ARRaycastManager raycastManager;
    private List<ARRaycastHit> hits = new();

    void Update()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                if (raycastManager.Raycast(touch.position, hits, TrackableType.Planes))
                {
                    Pose hitPose = hits[0].pose;

                    GameObject textObj = new GameObject("ARText");

                    textObj.transform.position = hitPose.position;
                    textObj.transform.rotation = hitPose.rotation;

                    TextMeshPro tmp = textObj.AddComponent<TextMeshPro>();
                    tmp.text = "Merhaba AR Dünyası!";
                    tmp.fontSize = 5f;
                    tmp.alignment = TextAlignmentOptions.Center;
                    tmp.color = Color.white;

                    tmp.outlineColor = Color.black;
                    tmp.outlineWidth = 0.2f;
                }
            }
        }
    }
}
