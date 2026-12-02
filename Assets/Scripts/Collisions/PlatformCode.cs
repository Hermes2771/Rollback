using UnityEngine;
using DG.Tweening;

public class PlatformCode : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float delay;
    [SerializeField] private Vector3 start;
    [SerializeField] private Vector3 end;
    [SerializeField] bool frozen = false;

    void Awake()
    {
        transform.position = start;
        MovePlatform();
    }

    public void Freeze()
    {
        frozen = true;
        transform.DOKill(true);
    }

    public void Unfreeze()
    {
        frozen = false;
        MovePlatform();
    }

    void MovePlatform()
    {
        if (frozen) return;

        transform.DOMove(end, speed).SetDelay(delay).SetEase(Ease.Linear).OnComplete(
            delegate
            {
                transform.DOMove(start, speed).SetDelay(delay).SetEase(Ease.Linear).OnComplete(MovePlatform);
            }
        );
    }
}
