using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

[RequireComponent(typeof(ARTrackedImageManager))]
public class MarkerImageController : MonoBehaviour
{
    public GameObject defaultPrefab;
    public Text statusText, subText;
    public float minDistance = 0.18f;
    public float maxDistance = 0.9f;
    public float angleThreshold = 50f;
    public float poorTrackingHintAfter = 2f;

    private ARTrackedImageManager _imageManager;
    private readonly Dictionary<string, GameObject> _spawned = new();
    private float _notTrackingTime = 0;

    void Awake()
    {
        _imageManager = GetComponent<ARTrackedImageManager>();
    }

    void OnEnable()
    {
        _imageManager.trackedImagesChanged += OnTrackedImagesChanged;
    }
    void OnDisable()
    {
        _imageManager.trackedImagesChanged -= OnTrackedImagesChanged;
    }
    private void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs args)
    {
        foreach (var added in args.added)
        {
            var name = added.referenceImage.name;
            var go = Instantiate(defaultPrefab, added.transform);
            go.name = $"{name}_Instance";
            _spawned[name] = go;

            UpdateSpawnedTransform(added, go);
            go.SetActive(added.trackingState == TrackingState.Tracking);
        }

        foreach (var updated in args.updated)
        {
            var name = updated.referenceImage.name;
            if (_spawned.TryGetValue(name, out var go))
            {
                UpdateSpawnedTransform(updated, go);
                go.SetActive(updated.trackingState == TrackingState.Tracking);
            }
        }

        foreach (var removed in args.removed)
        {
            var name = removed.referenceImage.name;
            if (_spawned.TryGetValue(name, out var go))
            {
                Destroy(go);
                _spawned.Remove(name);
            }
        }
    }

    private void UpdateSpawnedTransform(ARTrackedImage tracked, GameObject go)
    {
        go.transform.localPosition = new Vector3(0f, 0.01f, 0f);
        go.transform.localRotation = Quaternion.identity;
    }
    public void Update()
    {
        UpdateHits();
    }

    private void UpdateHits()
    {
        ARTrackedImage activeTracked = null;
        foreach (var t in _imageManager.trackables)
        {
            if (t.trackingState == TrackingState.Tracking)
            {
                activeTracked = t;
                break;
            }
        }
        if (activeTracked == null)
        {
            _notTrackingTime += Time.deltaTime;
            if (statusText) statusText.text = "Marker Görünmüyor!";
            if (subText)
            {
                if (_notTrackingTime > poorTrackingHintAfter)
                {
                    subText.text = "Daha iyi ışık dene, yansımaları azalt, telefonu yavaşça hareket ettir";
                }
                else
                {
                    subText.text = "Markeri kadraja al, telefonu yavaşça hareket ettir!";
                }
            }
            return;
        }
        _notTrackingTime = 0f;

        var cam = Camera.main;
        float distance = Vector3.Distance(cam.transform.position, activeTracked.transform.position);

        float angle = Vector3.Angle(cam.transform.forward, -activeTracked.transform.forward);

        string mainMsg = "Marker Bulundu!";
        string subMsg = "Harika, sabit dur!";

        if (distance < minDistance)
        {
            mainMsg = "Uzaklaş";
            subMsg = "Telefonu markerdan uzaklaştır";
        }
        else if (distance > maxDistance)
        {
            mainMsg = "Yakınlaş";
            subMsg = "Telefonu markera yakınlaştır";
        }
        else if (angle > angleThreshold)
        {
            mainMsg = "Marker açısını düzelt";
            subMsg = "Telefonu daha dik tut!";
        }

        if(statusText) statusText.text = mainMsg;
        if(subText) subText.text = subMsg;
    }
}
