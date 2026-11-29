using UnityEngine;
using UnityEngine.Events;

public class AnimationCallback : MonoBehaviour
{
    public UnityEvent on_finish;
    public UnityEvent on_start;

    public void InvokeStart()
    {
        on_start.Invoke();
    }
    public void InvokeFinish()
    {
        on_finish.Invoke();
    }
}
