using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;

[RequireComponent(typeof(ARFaceManager))]
public class FaceAppController : MonoBehaviour
{
    public GameObject glassPrefab;
    public Text status, Sub;

    public float minDistance = 0.25f;
    public float maxDistance = 0.8f;
    public float poorTrackingAfter = 2f;

    private ARFaceManager _faceManager;
    private ARFace _activeFace;
    private GameObject _glass;
    private float _noFaceTimer = 0f;

    void Awake()
    {
        _faceManager = GetComponent<ARFaceManager>();
    }
    void OnEnable()
    {
        _faceManager.facesChanged += OnFacesChanged;
    }
    void OnDisable()
    {
        _faceManager.facesChanged -= OnFacesChanged;
    }

    void Update()
    {
        UpdateUIHits();
    }

    private void OnFacesChanged(ARFacesChangedEventArgs args)
    {
        foreach (var added in args.added)
        {
            if (_activeFace == null)
            {
                _activeFace = added;

                if (_glass == null && glassPrefab != null)
                {
                    _glass = Instantiate(glassPrefab);
                    FitGlasses(_activeFace, true);
                }
            }
        }
        foreach (var updated in args.updated)
        {
            if (_activeFace == updated)
            {
                FitGlasses(_activeFace, false);
            }
        }

        foreach (var removed in args.removed)
        {
            if (_activeFace == removed)
            {
                _activeFace = null;
                if (_glass != null) _glass.SetActive(false);
            }
        }
    }
    private void UpdateUIHits()
    {
        if (_activeFace == null)
        {
            _noFaceTimer += Time.deltaTime;
            if (status) status.text = "Yüz bulunamadı!";
            if (Sub)
            {
                Sub.text = (_noFaceTimer > poorTrackingAfter) ? "Işığa dön ve ön kameraya bak" : "Ön kameraya yüzünü çevir, sabit dur";
            }
            return;
        }

        _noFaceTimer = 0f;

        var cam = Camera.main;
        if (cam != null)
        {
            float d = Vector3.Distance(cam.transform.position, _activeFace.transform.position);

            string main = "Yüz Algılandı!";
            string sub = "Hareket et, gözlük uyumunu dene";

            if (d < minDistance) { main = "Uzaklaş"; sub = "Telefona çok yaklaştın"; }
            else if (d > maxDistance) { main = "Yakınlaş"; sub = "Telefona biraz yaklaş"; }

            if (status) status.text = main;
            if (Sub) Sub.text = sub;
        }
    }
    private void FitGlasses(ARFace face, bool forceShow)
    {
        if (_glass == null || face == null) return;

        var left = face.leftEye;
        var right = face.rightEye;

        if (left != null && right != null)
        {
            Vector3 mid = (left.position + right.position) * 0.5f;

            Quaternion rot = Quaternion.LookRotation(face.transform.forward, Vector3.up);
            float forwardOffset = 0.01f;
            Vector3 pos = mid + face.transform.forward * forwardOffset;
            _glass.transform.SetPositionAndRotation(pos, rot);

            float eyeDist = Vector3.Distance(left.position, right.position);
            float scaleFactor = eyeDist * 2.0f;
            _glass.transform.localScale = Vector3.one * scaleFactor;

            if (forceShow) _glass.SetActive(true);
            else if(!_glass.activeSelf) _glass.SetActive(false);
        }
    }
}
