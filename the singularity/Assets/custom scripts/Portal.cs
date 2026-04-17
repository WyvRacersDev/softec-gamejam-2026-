using StarterAssets;
using Unity.VisualScripting;
using UnityEngine;

public class Portal : MonoBehaviour
{
    public Portal LinkedPortal;
    public Transform PortalSurface;

    private float _cooldown = 0f;

    private void Update()
    {
        if (_cooldown > 0f) _cooldown -= Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_cooldown > 0f) return;

        FirstPersonController fpc = other.GetComponent<FirstPersonController>();

        if (fpc != null) TeleportPlayer(fpc);
      
        LinkedPortal._cooldown = 0.5f;
        _cooldown = 0.5f;
    }

    void TeleportPlayer(FirstPersonController fpc)
    {
        CharacterController cc = fpc.GetComponent<CharacterController>();

        ObjectPickup Opc = cc.GetComponent<ObjectPickup>();


        Opc.Drop();

        // rotate velocity through portal
        Vector3 incomingVelocity = new Vector3(
            fpc._externalVelocity.x,
            fpc.GetVerticalVelocity(),
            fpc._externalVelocity.z
        );
        Vector3 outgoingVelocity = RotateVelocity(incomingVelocity);

        // teleport position + rotation
        cc.enabled = false;
        fpc.transform.position = TransformPosition(fpc.transform.position);
        //fpc.transform.rotation = RotateRotation(fpc.transform.rotation);
        cc.enabled = true;

        // apply transferred velocity
        //fpc.SetVerticalVelocity(outgoingVelocity.y);
        //fpc._externalVelocity = new Vector3(outgoingVelocity.x, 0f, outgoingVelocity.z);
    }

    Vector3 TransformPosition(Vector3 pos)
    {
        Vector3 rel = PortalSurface.InverseTransformPoint(pos);
        return LinkedPortal.PortalSurface.TransformPoint(rel);
    }

    Quaternion RotateRotation(Quaternion rot)
    {
        Quaternion diff = LinkedPortal.PortalSurface.rotation
                        * Quaternion.Inverse(PortalSurface.rotation);
        return diff * rot;
    }

    Vector3 RotateVelocity(Vector3 velocity)
    {
        Quaternion diff = LinkedPortal.PortalSurface.rotation
                        * Quaternion.Inverse(PortalSurface.rotation);
        return diff * velocity;
    }
}