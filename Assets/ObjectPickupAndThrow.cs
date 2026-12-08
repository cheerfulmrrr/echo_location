using UnityEngine;

public class ObjectPickupAndThrow : MonoBehaviour
{
    [Header("Настройки дистанции")]
    public float pickupDistance = 3f;
    public Transform holdPoint;

    [Header("Настройки броска")]
    public float throwForce = 15f;
    public KeyCode pickupKey = KeyCode.E;

    [Header("Ссылки")]
    public Camera playerCamera;

    private DistractionObject heldObject;

    void Start()
    {
        if (playerCamera == null)
        {
            playerCamera = Camera.main;
        }

        if (holdPoint == null && playerCamera != null)
        {
            GameObject newHoldPoint = new GameObject("HoldPoint");
            newHoldPoint.transform.parent = playerCamera.transform;
            newHoldPoint.transform.localPosition = new Vector3(0.5f, -0.4f, 1.2f);
            holdPoint = newHoldPoint.transform;
        }
    }

    void Update()
    {
        if (heldObject == null)
        {
            if (Input.GetKeyDown(pickupKey))
            {
                TryPickupObject();
            }
        }
        else
        {
            KeepObjectInHand();

            if (Input.GetMouseButtonDown(0))
            {
                ThrowHeldObject();
            }
            else if (Input.GetKeyDown(pickupKey))
            {
                DropHeldObject();
            }
        }
    }

    void TryPickupObject()
    {
        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, pickupDistance))
        {
            DistractionObject pickupTarget = hit.collider.GetComponent<DistractionObject>();
            if (pickupTarget != null)
            {
                heldObject = pickupTarget;
                heldObject.SetGrabbed(true);

                Collider col = heldObject.GetComponent<Collider>();
                if (col != null) col.isTrigger = true;
            }
        }
    }

    void KeepObjectInHand()
    {
        heldObject.transform.position = Vector3.Lerp(heldObject.transform.position, holdPoint.position, Time.deltaTime * 15f);
        heldObject.transform.rotation = Quaternion.Lerp(heldObject.transform.rotation, holdPoint.rotation, Time.deltaTime * 15f);
    }

    void ThrowHeldObject()
    {
        DistractionObject objToThrow = heldObject;
        heldObject = null;

        Collider col = objToThrow.GetComponent<Collider>();
        if (col != null) col.isTrigger = false;

        objToThrow.SetGrabbed(false);
        objToThrow.Launch();

        Rigidbody rb = objToThrow.GetComponent<Rigidbody>();
        if (rb != null)
        {
            Vector3 throwDir = playerCamera.transform.forward;
            rb.AddForce((throwDir + Vector3.up * 0.1f).normalized * throwForce, ForceMode.Impulse);
        }
    }

    void DropHeldObject()
    {
        DistractionObject objToDrop = heldObject;
        heldObject = null;

        Collider col = objToDrop.GetComponent<Collider>();
        if (col != null) col.isTrigger = false;

        objToDrop.SetGrabbed(false);
    }
}