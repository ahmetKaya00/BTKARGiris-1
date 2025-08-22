using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class PlaceAndMeasureLite : MonoBehaviour
{
    [Header("AR")]
    public Camera arCamera;
    public ARRaycastManager raycastManager;
    public ARPlaneManager planeManager;

    [Header("UI")]
    public Text distanceText; // opsiyonel

    [Header("Object")]
    public GameObject placeablePrefab;
    public bool onlyHorizontal = true;

    [Range(0f, 1f)] public float smooth = 0.25f;

    static readonly List<ARRaycastHit> hits = new();
    GameObject spawned;
    float smoothed = -1f;

    void Update()
    {
        // UI üstüne dokunma ise AR raycast yapma
        if (IsPointerOverUI()) return;

        // Her karede mevcut nesnenin mesafesini güncelle
        UpdateDistance();

        if (Input.touchCount == 0) return;
        var touch = Input.GetTouch(0);
        if (touch.phase != TouchPhase.Began) return;

        // Plane içine raycast
        if (!raycastManager.Raycast(touch.position, hits, TrackableType.PlaneWithinPolygon)) return;

        // Geçerli ilk vuruşu seç
        var hit = PickValidHit(hits);
        if (hit.trackableId == TrackableId.invalidId) return;

        var pose = hit.pose;

        if (spawned == null)
            spawned = Instantiate(placeablePrefab, pose.position, pose.rotation);
        else
            spawned.transform.SetPositionAndRotation(pose.position, pose.rotation);
    }

    ARRaycastHit PickValidHit(List<ARRaycastHit> list)
    {
        foreach (var h in list)
        {
            if (!onlyHorizontal) return h;

            // TrackableId'den plane al
            if (planeManager)
            {
                var plane = planeManager.GetPlane(h.trackableId);
                if (plane != null && plane.alignment == PlaneAlignment.HorizontalUp)
                    return h;
            }
            else
            {
                // PlaneManager yoksa pozdan yaklaşık kontrol
                if (Vector3.Dot(Vector3.up, h.pose.up) > 0.8f) return h;
            }
        }
        return default; // invalid
    }

    void UpdateDistance()
    {
        if (spawned == null || arCamera == null || distanceText == null) return;

        float meters = Vector3.Distance(arCamera.transform.position, spawned.transform.position);
        if (smoothed < 0f) smoothed = meters;

        // Basit yumuşatma
        float t = Mathf.Clamp01(Time.deltaTime / Mathf.Max(0.0001f, 1f - smooth));
        smoothed = Mathf.Lerp(smoothed, meters, t);

        distanceText.text = $"{smoothed:0.00} m";
    }

    bool IsPointerOverUI()
    {
        if (EventSystem.current == null) return false;

#if UNITY_EDITOR
        return EventSystem.current.IsPointerOverGameObject();
#else
        return Input.touchCount > 0 && EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId);
#endif
    }
}