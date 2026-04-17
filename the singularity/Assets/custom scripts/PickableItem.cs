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

    [Header("Outline")]
    public Material OutlineMaterial;
    public float OutlineScale = 1.05f;

    private GameObject _outlineObject;
    void Awake()
    {
        OgPos = transform.position;
        OgRot = transform.rotation;
        Rb = gameObject.GetComponent<Rigidbody>();
        Cd = gameObject.GetComponent<Collider>();
        SetupOutline();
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

    void SetupOutline()
    {
        if (OutlineMaterial == null) return;

        // create a new instance so we don't modify the shared material
        Material outlineMat = new Material(OutlineMaterial);
        outlineMat.SetFloat("_Cull", 1f); // 1 = Front culling = only back faces render

        _outlineObject = new GameObject("Outline");
        _outlineObject.transform.SetParent(transform);
        _outlineObject.transform.localPosition = Vector3.zero;
        _outlineObject.transform.localRotation = Quaternion.identity;
        _outlineObject.transform.localScale = Vector3.one * OutlineScale;

        MeshFilter mf = _outlineObject.AddComponent<MeshFilter>();
        MeshRenderer mr = _outlineObject.AddComponent<MeshRenderer>();
        mf.mesh = GetComponent<MeshFilter>().mesh;
        mr.material = outlineMat;

        _outlineObject.layer = gameObject.layer;
    }

    private void OnTriggerExit(Collider other)
    {
        if(!Picked_Up)
        {
            StartCoroutine(Dupe());
        }
    }
}