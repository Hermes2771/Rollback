using Unity.VisualScripting;
using UnityEngine;
public enum PlayerStates {None, FreeMove, Frozen}

public class PlayerCore : MonoBehaviour
{
    public PlayerStates player_state;
    public float throw_force;

    [Header("Component References")]
    [SerializeField] private Rigidbody player_rb;

    [Header("Throw Data")]
    [SerializeField] private Vector3 start_pos;
    [SerializeField] private Vector3 end_pos;
    Vector3 dir;


    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            start_pos = Input.mousePosition;
        }
        if (Input.GetMouseButtonUp(0))
        {
            end_pos = Input.mousePosition;

            start_pos.z = 0f;
            end_pos.z = 0f;

            dir = (start_pos - end_pos).normalized;
            float distance = Mathf.Lerp(1f, 5f, Mathf.Abs(Vector3.Distance(start_pos, end_pos)) / 300f);
           // Debug.Log("Distance: " + distance);
            player_rb.AddForce(dir * Time.deltaTime * throw_force * distance, ForceMode.VelocityChange);
        }
    }
}
