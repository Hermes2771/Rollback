using UnityEngine;
using DG.Tweening;

public class LavaCollider : MonoBehaviour
{
    [SerializeField] private LevelHandler level_handler;
    [SerializeField] private ParticleSystem splash;

    [SerializeField] private Rigidbody player_rb;
    [SerializeField] private CameraController camera_ctrl;
    bool killing = false;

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
        if (hit.CompareTag("Player") && !killing)
        {
            killing = true;
            
            camera_ctrl.state = CameraState.Unlocked;

            ParticleSystem splash_sfx = Instantiate(splash);
            splash_sfx.transform.position = player_rb.position - new Vector3(0f, player_rb.transform.localScale.y / 2, 0f);
            splash_sfx.Play();

            level_handler.RestartLevel();
        }
    }
}
