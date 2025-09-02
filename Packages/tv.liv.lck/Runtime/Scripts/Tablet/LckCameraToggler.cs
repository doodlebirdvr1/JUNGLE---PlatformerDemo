using Liv.Lck.Tablet;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LckCameraToggler : MonoBehaviour
{
    private const string CAMERA_ON = "On";
    private const string CAMERA_OFF = "Off";
    [SerializeField]
    private List<GameObject> _cameras = new List<GameObject>();
    [SerializeField]
    private TextMeshProUGUI _textMesh;
    [SerializeField]
    private LCKCameraController _cameraController;
   
    public void OnToggleChanged(bool isOn)
    {
        foreach (GameObject cam in _cameras)
        {
            cam.SetActive(isOn);
        }

        if (isOn)
        {
            _textMesh.text = CAMERA_ON;
            _cameraController.CameraModeChanged(_cameraController._currentCameraMode);
        }
        else
        {
            _textMesh.text = CAMERA_OFF;
        }

        
    }

}
