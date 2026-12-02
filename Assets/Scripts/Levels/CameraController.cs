using UnityEngine;
using DG.Tweening;
public enum CameraState {None, Locked, Unlocked}
public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset;
    [SerializeField] private float move_delay;
    [SerializeField] private float look_delay;
    public CameraState state;

    void FixedUpdate()
    {
        if (state == CameraState.Locked)
        {
            FollowTarget();
        }
    }

    void FollowTarget()
    {
        transform.DOMove(target.position + offset, move_delay);
        transform.DOLookAt(target.position, look_delay);
    }
    
    public void LockCamera()
    {
        state = CameraState.Locked;
    }

    public void UnlockCamera()
    {
        Debug.Log("Unlocking camera.");
        state = CameraState.Unlocked;
    }
}
