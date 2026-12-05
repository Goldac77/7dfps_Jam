using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    [SerializeField] LayerMask enemyLayer;

    public bool IsZoneOccupied()
    {
        BoxCollider box = GetComponent<BoxCollider>();

        Vector3 center = box.transform.TransformPoint(box.center);
        Vector3 scale = box.transform.lossyScale;
        Vector3 halfExtents = Vector3.Scale(box.size, new Vector3(Mathf.Abs(scale.x), Mathf.Abs(scale.y), Mathf.Abs(scale.z))) * 0.5f;

        return Physics.CheckBox(center, halfExtents, box.transform.rotation, enemyLayer, QueryTriggerInteraction.Collide);
    }
}
