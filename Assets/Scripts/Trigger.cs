using UnityEngine;
using UnityEngine.Events;


public class Trigger : MonoBehaviour
{
    public TriggerType Type;

    //Size of the trigger
    public Vector3 Size;

    //Making two type of Trigger type so even if character is not moved by rigidbody it's work.
    public UnityEvent OnActivated;
    public bool isLastTrigger;

    private BoxCollider Collider;
    private Bounds bounds;
    public bool DisableTriggerAfterOnce;


    private void Awake() {


        bounds = new Bounds(Vector3.zero, Size);


    }
    private void OnValidate() {
        if (Type == TriggerType.Collider && Collider == null)
        {
            if(!TryGetComponent(out Collider))
                Collider = gameObject.AddComponent<BoxCollider>();
        }

        if(Collider!=null)
            Collider.size = Size;
        bounds = new Bounds(Vector3.zero, Size);
    }
    
    private void Update()
    {
        if(Type == TriggerType.Collider)
        {
            return;
        }

        if(bounds.Contains(transform.InverseTransformPoint(GameHelper.Character.position)))
        {
            trigger();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(Type==TriggerType.Position) return;

        if (other.transform.IsChildOf(GameHelper.Character))
        {
            trigger();
        }
    }

    private void trigger()
    {
        if(DisableTriggerAfterOnce)
            gameObject.SetActive(false);
        OnActivated.Invoke();

        if(isLastTrigger)
        {
            GameManagerSingleton.Instance.AnnounceGameWin();
        }

        #if UNITY_EDITOR
        passTimeCounter = passTime;
        #endif
    }



    #if UNITY_EDITOR

    [Header("Editor Visuals")]
    public Color WaitColor = Color.green;
    public Color ActivatedColor = Color.red;
    public float passTime = 1;
    private float passTimeCounter = -1;
    private void OnDrawGizmos()
    {
        if(Type == TriggerType.Collider) return;

        var old_matrix = Gizmos.matrix;
        var old_color = Gizmos.color;

        Gizmos.matrix = transform.localToWorldMatrix;

        Gizmos.color = Color.Lerp(WaitColor,ActivatedColor,Mathf.Max(passTimeCounter,0)/passTime);

        Gizmos.DrawWireCube(Vector3.zero,Size);

        if(passTimeCounter>0)
            passTimeCounter -= Time.deltaTime;

        Gizmos.color = old_color;
        Gizmos.matrix = old_matrix;
    }

    #endif

    public enum TriggerType
    {
        Collider,
        Position
    }
}

