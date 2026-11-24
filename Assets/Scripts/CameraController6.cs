using UnityEngine;
using DG.Tweening;

public class CameraController6 : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset;
    [SerializeField] private float move_delay;
    [SerializeField] private float look_delay;

    void FixedUpdate()
    {
        FollowTarget();
    }

    void FollowTarget()
    {
        transform.DOMove(target.position + offset, move_delay);
        transform.DOLookAt(target.position, look_delay);
    }
}
