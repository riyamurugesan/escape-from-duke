using UnityEngine;
using UnityEngine.XR;

public class VRPointerRay : MonoBehaviour
{
    [Header("Ray & Line Setup")]
    public Transform rayOrigin;
    public LineRenderer lineRenderer;
    public float maxDistance = 10f;
    public LayerMask interactableMask = ~0;

    private bool wasTriggerPressed;

    void Start()
    {
        if (lineRenderer != null)
        {
            lineRenderer.positionCount = 2;
        }
    }

    void Update()
    {
        Transform origin = rayOrigin != null ? rayOrigin : transform;
        Ray ray = new Ray(origin.position, origin.forward);
        RaycastHit hit;

        bool hasHit = Physics.Raycast(ray, out hit, maxDistance, interactableMask);
        Vector3 endPoint = hasHit ? hit.point : origin.position + (origin.forward * maxDistance);

        if (lineRenderer != null)
        {
            lineRenderer.SetPosition(0, origin.position);
            lineRenderer.SetPosition(1, endPoint);
        }

        if (hasHit && ClickedThisFrame())
        {
            IVRClickable clickable = hit.transform.GetComponentInParent<IVRClickable>();
            if (clickable != null)
            {
                clickable.OnVRClick(hit.transform.gameObject);
            }
        }
    }

    private bool ClickedThisFrame()
    {
        if (Input.GetMouseButtonDown(0))
        {
            return true;
        }

        InputDevice rightHand = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
        if (rightHand.isValid && rightHand.TryGetFeatureValue(CommonUsages.triggerButton, out bool pressed))
        {
            bool justPressed = pressed && !wasTriggerPressed;
            wasTriggerPressed = pressed;
            return justPressed;
        }

        wasTriggerPressed = false;
        return false;
    }
}