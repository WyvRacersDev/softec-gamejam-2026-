using StarterAssets;
using UnityEngine;

public class ObjectPickup : MonoBehaviour
{
    [Header("Pickup Settings")]
    public float PickupRange = 3f;
    public float HoldDistance = 2.5f;
    public float HoldSmoothing = 10f;

    private PickableItem _heldItem;
    private Transform _cameraTransform;
    private StarterAssetsInputs _input;

    void Start()
    {
        _cameraTransform = Camera.main.transform;
        _input = GetComponent<StarterAssetsInputs>();
    }

    void Update()
    {
        if (_input.interact)
        {
            _input.interact = false;
            if (_heldItem == null) TryPickup();
            else Drop();
        }

        if (_heldItem != null) HoldObject();
    }

    void TryPickup()
    {
        Ray ray = new Ray(_cameraTransform.position, _cameraTransform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, PickupRange))
        {
            PickableItem item = hit.collider.GetComponent<PickableItem>();
            if (item == null) return;

            _heldItem = item;
            _heldItem.Rb.useGravity = false;
            _heldItem.Rb.linearDamping = 10f;
            _heldItem.Rb.constraints = RigidbodyConstraints.FreezeRotation;
            _heldItem.TimeTravel();
        }
        Debug.Log("tried to pick sumn up lool");
    }

    void HoldObject()
    {
        Vector3 targetPosition = _cameraTransform.position
                               + _cameraTransform.forward * HoldDistance;

        Vector3 moveDirection = targetPosition - _heldItem.Rb.position;
        _heldItem.Rb.linearVelocity = moveDirection * HoldSmoothing;
    }

    public void Drop()
    {
        if (_heldItem == null) return;

        _heldItem.Rb.useGravity = true;
        _heldItem.Rb.linearDamping = 0f;
        _heldItem.Rb.constraints = RigidbodyConstraints.None;
        _heldItem = null;
    }

    void LateUpdate()
    {
        if (_heldItem == null) return;

        float dist = Vector3.Distance(
            _cameraTransform.position,
            _heldItem.Rb.position
        );

        if (dist > PickupRange * 2f) Drop();
    }
}