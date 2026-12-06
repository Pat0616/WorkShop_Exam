using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraOrbitController : MonoBehaviour
{
    [SerializeField] private CameraDragZone dragZone;
    [SerializeField] private Transform cameraTarget;
    [SerializeField] private float sensitivity = 0.2f;

    [Header("Keyboard Testing")]
    [SerializeField] private float keyboardRotationSpeed = 100f;

    private float targetAngle;

    private void FixedUpdate()
    {

        //Mobile Dragging
        if (dragZone.IsDragging)
        {
            targetAngle += dragZone.DragDeltaX * sensitivity;
        }





        // A = Rotate Left for Testing
        if (Input.GetKey(KeyCode.A))
        {
            targetAngle -= keyboardRotationSpeed * Time.deltaTime;
        }

        // D = Rotate Right for Testing
        if (Input.GetKey(KeyCode.D))
        {
            targetAngle += keyboardRotationSpeed * Time.deltaTime;
        }


        cameraTarget.rotation = Quaternion.Euler(0f, targetAngle, 0f);
    }

}
