using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.EventSystems;   // <-- EKLE

[RequireComponent(typeof(ARRaycastManager))]
public class PlaceOnPlane : MonoBehaviour
{
    public GameObject prefab;
    ARRaycastManager rm;
    GameObject spawned;
    static List<ARRaycastHit> hits = new();

    void Awake() => rm = GetComponent<ARRaycastManager>();

    void Update()
    {
        if (Input.touchCount == 0) return;
        var t = Input.GetTouch(0);

        // 1) UI üzerindeyse DÖN
        if (IsTouchOverUI(t)) return;

        if (t.phase != TouchPhase.Began) return;

        if (rm.Raycast(t.position, hits, TrackableType.PlaneWithinPolygon))
        {
            var pose = hits[0].pose;
            if (spawned == null) spawned = Instantiate(prefab, pose.position, pose.rotation);
            else spawned.transform.SetPositionAndRotation(pose.position, pose.rotation);
        }
    }

    // === Dokunuş UI’nin üstünde mi? ===
    bool IsTouchOverUI(Touch t)
    {
        if (EventSystem.current == null) return false;

        // Mobil için doğru kullanım: fingerId ile
        if (EventSystem.current.IsPointerOverGameObject(t.fingerId)) return true;

        // Ek güvence: UI raycast taraması
        var ped = new PointerEventData(EventSystem.current) { position = t.position };
        var results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(ped, results);
        return results.Count > 0;
    }
}