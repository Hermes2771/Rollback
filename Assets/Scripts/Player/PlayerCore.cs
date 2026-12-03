using System;
using UnityEngine;
using UnityEngine.InputSystem;
public enum PlayerStates {None, FreeMove, Frozen}

public class PlayerCore : MonoBehaviour
{
    public PlayerStates player_state;
    public float throw_force;
    public float range;

    [Header("Component References")]
    [SerializeField] private Rigidbody player_rb;
    [SerializeField] private AudioHandler audio_handler;

    [Header("Throw Data")]
    [SerializeField] private Vector3 start_pos;
    [SerializeField] private Vector3 end_pos;
    Vector3 dir;
    float diff;
    Vector3 stretch_pos;

    [Header("Arrow")]
    [SerializeField] private Transform arrow;
    [SerializeField] private Transform arrow_prefab;

    [Header("Raycasting")]
    [SerializeField] private float raycast_dist;
    int ground_mask;

    private Vector3 min_size;
    private Vector3 max_size;

    void Awake()
    {
        ground_mask = 1 << LayerMask.NameToLayer("Ground");
        audio_handler = GameObject.FindAnyObjectByType<AudioHandler>();

        min_size = new Vector3(arrow_prefab.localScale.x, arrow_prefab.localScale.y, arrow_prefab.localScale.z / 2);
        max_size = new Vector3(18.3f, 91f, 40f);
    }

    void Update()
    {
        if (player_state != PlayerStates.FreeMove) return;
        PlayerInputs();
    }

    void LateUpdate()
    {
        if (player_state != PlayerStates.FreeMove) return;
        if (Input.GetMouseButton(0))
        {
            try
            {
                Vector3 base_pos = transform.position + (dir * 3f);
                stretch_pos = Input.mousePosition;

                Vector3 cube_spos = Camera.main.WorldToScreenPoint(transform.position);
              //  Debug.Log("Cube pos: "+ cube_spos + ", mouse pos: "+ stretch_pos);
                diff = Mathf.Sqrt(Mathf.Pow(cube_spos.x - stretch_pos.x, 2) + Mathf.Pow(cube_spos.y - stretch_pos.y, 2));
                float lerp =  Mathf.Abs(diff) / range;
                arrow.localScale = Vector3.Lerp(min_size, max_size, Mathf.Lerp(0f, 1f, lerp));
                arrow.position = base_pos + Vector3.Lerp(Vector3.zero, arrow.forward * 3f, lerp);
            }
            catch (Exception)
            {
                
            }
        }
        else
        {
            if (arrow != null)
            {
                try
                {
                    Destroy(arrow.gameObject);
                }
                catch (Exception)
                {
                    
                }
            }
        }
    }
    
    RaycastHit? RaycastAt()
    {
        RaycastHit raycast;

        //Debug.DrawRay(transform.position, -Vector3.up * raycast_dist, UnityEngine.Color.red, 5f);
        if (Physics.Raycast(transform.position, -Vector3.up, out raycast, raycast_dist, ground_mask))
        {
            return raycast;
        }

        return null;
    }

    void PlayerInputs()
    {
        try
        {
            RaycastHit grounded = (RaycastHit)RaycastAt();
          //  Debug.Log("Is grounded!");
        }
        catch (Exception)
        {
            if (arrow != null)
            {
                Destroy(arrow.gameObject);
            }

            return;
        }

        if (Input.GetMouseButton(0))
        {
            CreateArrow();
        }
        

        if (Input.GetMouseButtonUp(0) || Mouse.current.leftButton.wasReleasedThisFrame)
        {
            player_rb.linearVelocity = Vector3.zero;
            Vector3 max_throw = Vector3.ClampMagnitude(dir * throw_force * Mathf.Lerp(0.2f, 3f, Mathf.Abs(diff) / range), 15f);

            player_rb.linearVelocity = max_throw;
            dir = Vector3.zero;
            
            try
            {
                Destroy(arrow.gameObject);
            }
            catch (Exception)
            {
                
            }

            audio_handler.PlaySFX(transform.position, "PlayerShoot");
        }
    }

    void CreateArrow()
    {
        if (arrow != null)
        {
            Destroy(arrow.gameObject);
        }

        arrow = Instantiate(arrow_prefab);

        end_pos = Camera.main.WorldToScreenPoint(transform.position);
        dir = -(Input.mousePosition - end_pos);
        dir.z = 0f;
        dir.y *= 2f;
        dir.Normalize();

        arrow.transform.rotation = Quaternion.LookRotation(dir);
    }
}
