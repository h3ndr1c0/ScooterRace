using UnityEngine;
using Unity.Cinemachine;

public class CameraSwitcher : MonoBehaviour
{
    public CinemachineCamera ChaseCam;
    public CinemachineCamera FarCam;
    public CinemachineCamera IsoCam;

    private void Start()
    {
        
        ChaseCam.Priority = 0;
        FarCam.Priority = 0;
        IsoCam.Priority = 0;

        
        ChaseCam.Priority = 10;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            SwitchTo(IsoCam);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2)) 
        {
            SwitchTo(ChaseCam);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3)) 
        {
            SwitchTo(FarCam);
        }
    }

    private void SwitchTo(CinemachineCamera targetCam)
    {
        
        ChaseCam.Priority = 0;
        FarCam.Priority = 0;
        IsoCam.Priority = 0;

        
        targetCam.Priority = 10;
    }
}
