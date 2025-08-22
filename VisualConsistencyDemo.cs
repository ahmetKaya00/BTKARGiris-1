using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class VisualConsistencyDemo : MonoBehaviour
{
    [Header("AR Refs")]
    public Camera arCamera;                   // AR Camera
    public ARCameraManager cameraManager;     // AR Camera üzerindeki ARCameraManager
    public ARRaycastManager raycastManager;   // AR Session Origin üzerindeki ARRaycastManager
    public ARPlaneManager planeManager;       // (opsiyonel) düzlemleri göstermek/filtrelemek için

    [Header("Lighting")]
    public Light sceneLight;                  // Directional Light önerilir

    [Header("UI")]
    public Text statusText;                   // Durum metni
    public Text lightText;                    // Işık bilgisi

    [Header("Placeable")]
    public GameObject placeablePrefab;        // Yerleştirilecek prefab
    public Transform anchoorpoor;             // Objenin parent'ı (anchor/root)

    static readonly List<ARRaycastHit> hits = new();
    GameObject spawnedObject;

    void Awake()
    {
        // Güvenlik: cameraManager inspector'da atanmamışsa AR Camera'dan çek
        if (cameraManager == null && arCamera != null)
            cameraManager = arCamera.GetComponent<ARCameraManager>();
    }

    void OnEnable()
    {
        if (cameraManager != null)
        {
            // Light Estimation modlarını Inspector’dan açıyoruz.
            cameraManager.frameReceived += OnCameraFrameReceived;
        }
        else
        {
            Debug.LogWarning("ARCameraManager bulunamadı. Light estimation çalışmayabilir.");
        }
    }

    void OnDisable()
    {
        if (cameraManager != null)
            cameraManager.frameReceived -= OnCameraFrameReceived;
    }

    void Update()
    {
        // Tek dokunuşla yerleştir/taşı
        if (Input.touchCount == 0) return;

        var touch = Input.GetTouch(0);
        if (touch.phase != TouchPhase.Began) return;   // DÜZELTİLMİŞ: Began'da çalışsın

        if (raycastManager == null) return;

        if (!raycastManager.Raycast(touch.position, hits, TrackableType.PlaneWithinPolygon))
            return;

        var pose = hits[0].pose;

        if (spawnedObject == null)
        {
            spawnedObject = Instantiate(placeablePrefab, pose.position, pose.rotation, anchoorpoor);
            if (statusText) statusText.text = "Obje yerleştirildi.";
        }
        else
        {
            spawnedObject.transform.SetPositionAndRotation(pose.position, pose.rotation);
            if (statusText) statusText.text = "Obje taşındı.";
        }

        // Yerleştirme anında UI'yı en azından mevcut değerlerle güncelle
        if (lightText && sceneLight)
            lightText.text = $"Intensity: {sceneLight.intensity:0.00}  Color: #{ColorUtility.ToHtmlStringRGB(sceneLight.color)}";
    }

    // Işık tahmini verileri her kare geldiğinde burada okunur
    void OnCameraFrameReceived(ARCameraFrameEventArgs args)
    {
        if (sceneLight == null) return;

        bool wrote = false;

        // 1) Ana ışık şiddeti (lümen) -> Unity intensity
        if (args.lightEstimation.mainLightIntensityLumens.HasValue)
        {
            float lumens = args.lightEstimation.mainLightIntensityLumens.Value;
            sceneLight.intensity = Mathf.Clamp(lumens / 1000f, 0f, 2f); // basit normalizasyon
            if (lightText) lightText.text = $"Işık (lm): {lumens:0.0} → Intensity: {sceneLight.intensity:0.00}";
            wrote = true;
        }

        // 2) Renk düzeltmesi (renk sıcaklığına göre genel ton)
        if (args.lightEstimation.colorCorrection.HasValue)
        {
            sceneLight.color = args.lightEstimation.colorCorrection.Value;
        }

        // 3) (Varsa) ana ışık rengi
        if (args.lightEstimation.mainLightColor.HasValue)
        {
            sceneLight.color = args.lightEstimation.mainLightColor.Value;
        }

        // 4) (Varsa) ana ışık yönü — Directional Light ise uygula
        if (args.lightEstimation.mainLightDirection.HasValue && sceneLight.type == LightType.Directional)
        {
            Vector3 dir = args.lightEstimation.mainLightDirection.Value;
            sceneLight.transform.rotation = Quaternion.LookRotation(dir);
        }

        // UI yedek metni
        if (!wrote && lightText)
            lightText.text = "Işık verisi yok (henüz/cihaz desteklemiyor)";
    }
}