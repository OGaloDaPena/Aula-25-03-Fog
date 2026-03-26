using System.Collections;
using Fusion;
using System.Collections.Generic;
using UnityEngine;

public class ControllerCamera : NetworkBehaviour
{
    public Camera mainCamera;

    public override void Spawned()
    {
        if (HasInputAuthority)
        {
            mainCamera.enabled = true;
            mainCamera.GetComponent<AudioListener>().enabled = true;
        }
        else
        {
            mainCamera.enabled = false;
            
        }
    }
}
