using UnityEngine;

public class PortalCamera : MonoBehaviour
{
    public Transform PlayerCamera;      
    public Transform ThisPortal;        
    public Transform LinkedPortal;      
    public Camera PortalCam;

    void LateUpdate()
    {
        // find player's position relative to this portal  //ye to mei graphics processor ban gaya hoon 

        Matrix4x4 m = LinkedPortal.localToWorldMatrix
                    * ThisPortal.worldToLocalMatrix
                    * PlayerCamera.localToWorldMatrix;

        PortalCam.transform.SetPositionAndRotation(m.GetColumn(3), m.rotation);


    }

}