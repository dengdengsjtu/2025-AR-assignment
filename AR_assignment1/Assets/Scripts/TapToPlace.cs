using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
public class TapToPlace : MonoBehaviour
{
    public GameObject objectToPlace;
    public ARRaycastManager raycastManager;
    private List<ARRaycastHit> hits = new List<ARRaycastHit>();
    void Start()
    {
        Debug.Log("ARRaycastManager assigned? " + (raycastManager != null));
    }
    void Update()
    {
        if (Input.touchCount > 0)
        {
            Debug.Log("Touch detected! Count: " + Input.touchCount);
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                if (raycastManager.Raycast(touch.position, hits, TrackableType.PlaneWithinPolygon))
                {
                    Pose hitPose = hits[0].pose;
                    Debug.Log("Tapped on plane! Position: " + hitPose.position);
                    Instantiate(objectToPlace, hitPose.position, hitPose.rotation);
                }
                else
                { 
                    Debug.Log("No plane hit!");
                }
            }
        }
    }
}
