using UnityEngine;
using PrimeTween;
using UnityEngine.Events;

public class Door : MonoBehaviour
{
    public float ActivationDistance;

    private Vector3 Origin;
    public Vector3 Offset;
    bool Open;

    Tween current;

    public Ease ease;
    public bool CanOpen;

    public new Collider collider;

    public UnityEvent OnOpen,OnClose;
    void Awake()
    {
        collider = GetComponent<Collider>();
        Origin = transform.localPosition;
    }
    void Update()
    {
        var shouldOpen = Vector3.Distance(GameHelper.Character.position,transform.parent.position)<ActivationDistance;

        if (Open && !CanOpen)
        {
            current.Stop();
            current = Tween.LocalPosition(transform,Origin,0.7f,ease);
            Open = false;
            collider.enabled = true;
            return;
        }

        if (shouldOpen && !Open && CanOpen)
        {
            current.Stop();
            current = Tween.LocalPosition(transform,Origin+Offset,0.7f,ease);
            current.OnComplete(()=>collider.enabled =true);
            Open = true;

            OnOpen.Invoke();
        }
        else if(!shouldOpen && Open)
        {
            current.Stop();
            current = Tween.LocalPosition(transform,Origin,0.7f,ease);
            collider.enabled = true;
            Open = false;

            OnClose.Invoke();
        }
    }

    public void SetCanOpen(bool set)
    {
        CanOpen = set;
    }

}
