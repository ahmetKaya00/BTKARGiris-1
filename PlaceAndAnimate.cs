using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class PlaceAndAnimate : MonoBehaviour
{
    public Camera arCamera;
    public ARRaycastManager raycastManager;
    public ARPlaneManager planeManager;

    public Button walkButton;
    public Text statusText;

    public GameObject characterPrefab;

    static readonly List<ARRaycastHit> hits = new();
    GameObject spawnedCharacter;
    Animator animator;
    bool placed = false;

    void Awake()
    {
        if (statusText) statusText.text = "Ekrana Dokun, Karakteri yerleştir";
    }

    void OnEnable()
    {
        if (walkButton) walkButton.onClick.AddListener(OnWalkClicked);
    }
    void OnDisable()
    {
        if (walkButton) walkButton.onClick.RemoveListener(OnWalkClicked);
    }

    void Update()
    {
        if (Input.touchCount == 0) return;

        Touch touch = Input.GetTouch(0);
        if (touch.phase != TouchPhase.Began) return;

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(touch.fingerId)) return;

        if (!raycastManager.Raycast(touch.position, hits, TrackableType.PlaneWithinPolygon)) return;

        Pose hitPose = hits[0].pose;

        if (!placed)
        {
            spawnedCharacter = Instantiate(characterPrefab, hitPose.position, hitPose.rotation);
            animator = spawnedCharacter.GetComponent<Animator>();
            placed = true;
            if (statusText) statusText.text = "Karakter yerleştirildi.";
        }
        else
        {
            spawnedCharacter.transform.position = hitPose.position;
            spawnedCharacter.transform.rotation = hitPose.rotation;
            if (statusText) statusText.text = "Karakter konumuu güncellendi";
        }
    }
    void OnWalkClicked()
    {
        if (!animator)
        {
            if (statusText) statusText.text = "Önce karakteri yerleştir.";
            return;
        }
        bool isWalking = animator.GetBool("isWalking");
        animator.SetBool("isWalking", !isWalking);
        if(statusText)statusText.text = !isWalking ? "Yürüme başladı" : "Yürüme durdu";
    }
}
