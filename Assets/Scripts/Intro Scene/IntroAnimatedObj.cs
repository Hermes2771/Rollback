using UnityEngine;

public class IntroAnimatedObj : MonoBehaviour
{
    [SerializeField] private Animator pipe_anim;
    [SerializeField] private Rigidbody rb_title;
    [SerializeField] private Vector3 pos;
    public void DropNewTitle()
    {
        Rigidbody new_title = Instantiate(rb_title);
        new_title.position = pos;
    }

    public void BeginPipeAnimation()
    {
        pipe_anim.Play("Create");
    }
}
