using System.Collections;
using UnityEngine;

public class TrampolineCollider : MonoBehaviour
{
    [SerializeField] private float boop_power;
    [SerializeField] bool cd = true;
    [SerializeField] private AudioHandler audio_handler;

    void Awake()
    {
        audio_handler = GameObject.FindAnyObjectByType<AudioHandler>();
    }

    void OnCollisionEnter(Collision collision)
    {
        Transform hit = collision.transform;

        if (hit.CompareTag("Player") && cd)
        {
            Rigidbody rb = hit.root.GetComponent<Rigidbody>();
            rb.AddForce(transform.up * Time.deltaTime * boop_power, ForceMode.VelocityChange);
            StartCoroutine(Cooldown());
            audio_handler.PlaySFX(Camera.main.transform.position, "TrampolineBump");
        }
    }

    IEnumerator Cooldown()
    {
        cd = false;
        yield return new WaitForSeconds(0.3f);
        cd = true;
    }
}
