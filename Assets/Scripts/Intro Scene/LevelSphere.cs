using TMPro;
using UnityEngine;

public class LevelSphere : MonoBehaviour
{
    public Animator my_animator;
    public TMP_Text level_label;
    public CollisionCallback coll_cb;
    public Renderer my_renderer;
    
    public void ChangeStatus(Material color, int level)
    {
        level_label.text = level.ToString();
        my_renderer.material = color;
    }
}
