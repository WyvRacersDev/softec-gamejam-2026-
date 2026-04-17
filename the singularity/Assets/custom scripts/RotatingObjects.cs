using StarterAssets;
using UnityEngine;

public class RotatingObjects : MonoBehaviour
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private Vector3 OgPos;
    private Quaternion OgRot;

    public float XRotation;
    public float YRotation;
    public float ZRotation;
    
    //private Rigidbody Rb;
    public void Rotate()
    {
        transform.Rotate(XRotation * Time.deltaTime, YRotation * Time.deltaTime, ZRotation * Time.deltaTime);
        //seedha transform se collision detection cook ho rhi thi nvm us se aur bhi mout parh rhi

        //Quaternion deltaRotation = Quaternion.Euler(XRotation, YRotation, ZRotation);
        //Rb.MoveRotation(Rb.rotation * deltaRotation);
    }

    void Start()
    {

        OgPos=transform.position;
        OgRot=transform.rotation;
        //Rb= gameObject.AddComponent<Rigidbody>();
        //Rb.constraints= RigidbodyConstraints.FreezeAll;
        //gameObject.GetComponent<MeshCollider>().convex = true;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnCollisionStay(Collision collision)
    {
        FirstPersonController controller =collision.gameObject.GetComponent<FirstPersonController>();

        if (controller == null) return;

        foreach (ContactPoint contact in collision.contacts)
        {
            controller._externalVelocity += -contact.normal * 50f;
        }
    }

  public void ResetPos()
    {
        transform.position = OgPos;
        transform.rotation = OgRot;
    }
}
