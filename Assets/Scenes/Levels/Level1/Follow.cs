using UnityEngine;

public class Follow : MonoBehaviour
{
    public bool LimitRotation;
    public Vector2 RotationClamps;
    
    public float Speed = 10;
    public float ActivationDistance = 5;
    private void Awake() {
        if(transform.parent == null){
            transform.parent = new GameObject(gameObject.name).transform;
            transform.parent.rotation = transform.rotation;
        }
    }

    private Quaternion target;

    public Vector3 Addition;
    private void Update() {
        
        if(Vector3.Distance(GameHelper.Character.position,transform.position)>ActivationDistance) return;

        target = Quaternion.LookRotation(Camera.main.transform.position-transform.position);

        if (LimitRotation)
        {
            var angles = (target * Quaternion.Inverse(transform.parent.rotation)).eulerAngles;
            
            angles.x = Mathf.Clamp((angles.x-180)%180,-RotationClamps.x,RotationClamps.x);
            angles.y = Mathf.Clamp((angles.y-180)%180,-RotationClamps.y,RotationClamps.y);
        
            target = Quaternion.Euler(angles);
        }

        transform.rotation = Quaternion.Slerp(transform.rotation,target*Quaternion.Euler(Addition),Time.deltaTime*Speed);

/*      360->180
        0 -> -180

        if (LimitRotation)
        {
            var angles = transform.localEulerAngles;
            angles.x = Mathf.Clamp(angles.x,-RotationClamps.x,RotationClamps.x);
            angles.y = Mathf.Clamp(angles.y,-RotationClamps.y,RotationClamps.y);
        }
  */  }

}
