using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] public float zoomSpeed = 2.0f;
    [SerializeField] public Camera targetCamera;

    void Update()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");

        if (targetCamera != null)
        {
            Vector3 zoom = targetCamera.transform.right * scroll * zoomSpeed;
            Vector3 newPosition = new Vector3(targetCamera.transform.position.x + zoom.x, targetCamera.transform.position.y, targetCamera.transform.position.z);
            targetCamera.transform.position = newPosition;
        }
    }
}
