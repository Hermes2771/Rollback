using UnityEngine;
using UnityEngine.Events;

public class CollisionCallback : MonoBehaviour
{
    public UnityEvent on_coll;
    public UnityEvent on_exit;

    void OnTriggerEnter(Collider v)
    {
        on_coll.Invoke();
    }

    void OnTriggerExit(Collider v)
    {
        on_exit.Invoke();
    }
}
