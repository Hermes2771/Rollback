using UnityEngine;

public class LavaCollider : MonoBehaviour
{

    [SerializeField] private LevelHandler level_handler;
    [SerializeField] private ParticleSystem splash;

    [Header("Player Components")]
    [SerializeField] private Rigidbody player_rb;
    [SerializeField] private PlayerCore player_core;
    [SerializeField] private CameraController camera_ctrl;

    [Header("Settings")]
    [SerializeField] bool particles = true;
    bool debounce = false;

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
        if (hit.CompareTag("Player") && !debounce)
        {
            Debug.Log("Killing player! [LavaCollider]");
            debounce = true;
            camera_ctrl.state = CameraState.Unlocked;
            player_core.player_state = PlayerStates.Frozen;

            GameObject.FindAnyObjectByType<AudioHandler>().PlaySFX(Camera.main.transform.position, "Death");

            if (particles)
            {
                ParticleSystem splash_sfx = Instantiate(splash);
                splash_sfx.transform.position = player_rb.position - new Vector3(0f, player_rb.transform.localScale.y / 2, 0f);
                splash_sfx.Play();
            }

            level_handler.RestartLevel();
        }
    }
}
