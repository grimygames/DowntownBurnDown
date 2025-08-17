using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraSetup : MonoBehaviour
{
    public Camera mainCamera;
    public float targetAspectRatio = 16.0f / 9.0f;

    void Start()
    {
        mainCamera = Camera.main;
    }

    void Update()
    {
        float currentAspectRatio = (float)Screen.width / Screen.height;
        float scaleFactor = currentAspectRatio / targetAspectRatio;

        mainCamera.orthographicSize = 5f * scaleFactor;
    }
}