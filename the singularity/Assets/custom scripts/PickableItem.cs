using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class PickableItem : MonoBehaviour
{
    public Rigidbody Rb;
    public Collider Cd;

    public Vector3 OgPos;
    public Quaternion OgRot; //ya Allah bacha lein

    private bool Picked_Up = false;

    void Awake()
    {
        OgPos = transform.position;
        OgRot = transform.rotation;
        Rb = gameObject.GetComponent<Rigidbody>();
        Cd = gameObject.GetComponent<Collider>();
    }


    public void TimeTravel()
    {
        if (Picked_Up) return;
        Picked_Up = true;
        StartCoroutine(Dupe());
        Debug.Log("causing time travel uwu");
    }


    IEnumerator Dupe()
    {
        yield return new WaitForSeconds(5f);
        GameObject NewObj=Instantiate(gameObject, OgPos,OgRot);
        PickableItem NewPickScript=NewObj.GetComponent<PickableItem>();
        Rigidbody NewRB = NewObj.GetComponent<Rigidbody>();
        Collider NewCB = NewObj.GetComponent<Collider>();

        NewRB.constraints = RigidbodyConstraints.None;
        NewRB.useGravity = true;

        NewPickScript.Rb=NewRB;
        NewPickScript.Cd = NewCB;
        NewPickScript.Picked_Up = false;

    }
}