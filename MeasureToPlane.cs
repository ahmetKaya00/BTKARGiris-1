using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class MeasureToPlane : MonoBehaviour
{
    public Camera arCamera;
    public ARRaycastManager aRRaycastManager;
    public ARPlaneManager aRPlaneManager;
    public Text distanceText;
    public bool onlyHorizontalUp = false;

    [Range(0f, 1f)]
    public float smooth = 0.25f;

    static readonly List<ARRaycastHit> hits = new();

    float smoothedMeters = -1f;

    void Reset()
    {
        arCamera = Camera.main;
        aRRaycastManager = FindObjectOfType<ARRaycastManager>();
        aRPlaneManager = FindObjectOfType<ARPlaneManager>();
    }

    void Update()
    {
        if (arCamera == null || aRRaycastManager == null || aRPlaneManager == null) return;

        Vector2 center = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);

        TrackableType types = TrackableType.Planes;

        if (aRRaycastManager.Raycast(center, hits, types))
        {
            ARRaycastHit chosen = hits[0];

            if (onlyHorizontalUp && aRPlaneManager != null)
            {
                bool found = false;
                foreach (var h in hits)
                {
                    var plane = aRPlaneManager.GetPlane(h.trackableId);
                    if (plane != null && plane.alignment == PlaneAlignment.HorizontalUp)
                    {
                        chosen = h;
                        found = true;
                        break;
                    }
                }
                if (!found)
                {
                    distanceText.text = "Zemin Bulunamadı - Etrafı Tara!";
                    return;
                }
            }

            Vector3 hitPos = chosen.pose.position;

            float meters = Vector3.Distance(arCamera.transform.position, hitPos);
            if (smoothedMeters < 0f) smoothedMeters = meters;
            float t = 1f - Mathf.Pow(1f - smooth, Time.deltaTime * 60);
            smoothedMeters = Mathf.Lerp(smoothedMeters, meters, t);

            string planeInfo = "";
            if (aRPlaneManager != null)
            {
                var plane = aRPlaneManager.GetPlane(chosen.trackableId);
                if (plane != null)
                {
                    planeInfo = plane.alignment == PlaneAlignment.HorizontalUp ? "Yatay(Zemin)" :
                                plane.alignment == PlaneAlignment.HorizontalDown ? "Yatay(Tavan)" :
                                "Dikey";
                }
            }

            distanceText.text = $"Düzleme Mesafe: {smoothedMeters:F2} m" + (planeInfo != "" ? $"\n{planeInfo}" : "");
        }
        else
        {
            distanceText.text = "Düzlem bulunamadı!";
        }
    }
}
