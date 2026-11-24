using UnityEngine;

public class LavaCollider : MonoBehaviour
{
    [SerializeField] private LevelHandler level_handler;

    void OnTriggerEnter(Collider other)
    {
        level_handler.RestartLevel();
    }
}
