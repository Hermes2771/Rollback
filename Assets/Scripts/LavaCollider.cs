using UnityEngine;
using DG.Tweening;

public class LavaCollider : MonoBehaviour
{
    [SerializeField] private LevelHandler level_handler;
    [SerializeField] private ParticleSystem splash;

    [SerializeField] private Rigidbody player_rb;
    [SerializeField] private CameraController camera_ctrl;
    void Awake()
    {
        if (player_rb == null)
        {
            player_rb = GameObject.FindGameObjectWithTag("Player").GetComponent<Rigidbody>();
        }

        if (camera_ctrl == null)
        {
            camera_ctrl = GameObject.FindAnyObjectByType<CameraController>();
        }
    }
    void OnTriggerEnter(Collider other)
    {
        Transform hit = other.transform;
        if (hit.CompareTag("Player"))
        {
            Vector3 velocity = player_rb.linearVelocity;

            ParticleSystem splash_sfx = Instantiate(splash);
            splash_sfx.transform.position = player_rb.position;
            splash_sfx.Play();

            player_rb.isKinematic = true;
            camera_ctrl.state = CameraState.Unlocked;

            hit.DOMove(hit.position + (velocity * 10f), 1.5f).OnComplete(delegate
            {
                level_handler.RestartLevel();
            });
        }
    }
}
