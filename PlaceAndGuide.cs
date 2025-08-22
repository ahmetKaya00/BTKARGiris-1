using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class PlaceAndGuide : MonoBehaviour
{
    public Camera arCamera;
    public ARRaycastManager raycastManager;

    [Header("Prefabs (INSPECTOR'DAN ATA)")]
    public GameObject prefab;       // hedef küp prefabı
    public GameObject arrow;        // ok prefabı

    private static readonly List<ARRaycastHit> hits = new();
    private GameObject targetObject;
    private GameObject arrowObject;

    void Awake()
    {
        // Atanmamışsa güvenli bul
        if (!arCamera) arCamera = Camera.main;
        if (!raycastManager) raycastManager = FindObjectOfType<ARRaycastManager>();
    }

    void Update()
    {
        // Dokunma ile yerleştirme
        if (Input.touchCount > 0)
        {
            var touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                if (raycastManager && raycastManager.Raycast(touch.position, hits, TrackableType.PlaneWithinPolygon))
                {
                    Pose hitPose = hits[0].pose;

                    if (targetObject == null)
                    {
                        // **DOĞRU**: prefab'ı instantiate et
                        if (prefab == null)
                        {
                            Debug.LogError("Prefab atanmamış! Inspector'da 'prefab' alanına hedef küp prefabını sürükle.");
                            return;
                        }
                        targetObject = Instantiate(prefab, hitPose.position, hitPose.rotation);

                        // Ok oluştur
                        if (arrow == null)
                        {
                            Debug.LogError("Arrow prefab atanmamış! Inspector'da 'arrow' alanına ok prefabını sürükle.");
                            return;
                        }
                        arrowObject = Instantiate(arrow);
                    }
                    else
                    {
                        targetObject.transform.SetPositionAndRotation(hitPose.position, hitPose.rotation);
                    }
                }
            }
        }

        // Oku hedefe çevir
        if (arrowObject != null && targetObject != null && arCamera != null)
        {
            Vector3 direction = targetObject.transform.position - arCamera.transform.position;
            direction.y = 0f; // yalnızca yatayda baksın

            // Oku kameranın önünde sabit göster (0.5 m)
            arrowObject.transform.position = arCamera.transform.position + arCamera.transform.forward * 0.5f;
            arrowObject.transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
        }
    }
}