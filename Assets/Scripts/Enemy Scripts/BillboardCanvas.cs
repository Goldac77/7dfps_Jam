using UnityEngine;

public class BillboardCanvas : MonoBehaviour
{
    [SerializeField] HealthSystem healthSystem;
    Transform mainCamera;

    public void AssignBillboardCamera(Transform camera)
    {
        mainCamera = camera;
    }

    void LateUpdate()
    {
        transform.rotation = mainCamera.rotation;
    }
}
