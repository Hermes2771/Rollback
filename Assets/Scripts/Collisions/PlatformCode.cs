using UnityEngine;
using DG.Tweening;

public class PlatformCode : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float delay;
    [SerializeField] private Vector3 start;
    [SerializeField] private Vector3 end;

    void Awake()
    {
        transform.position = start;
        MovePlatform();
    }

    void MovePlatform()
    {
        transform.DOMove(end, speed).SetDelay(delay).OnComplete(
            delegate
            {
                transform.DOMove(start, speed).SetDelay(delay).OnComplete(MovePlatform);
            }
        );
    }
}
