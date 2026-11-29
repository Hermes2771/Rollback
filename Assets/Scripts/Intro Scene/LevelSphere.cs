using TMPro;
using UnityEngine;

public class LevelSphere : MonoBehaviour
{
    public Animator my_animator;
    public TMP_Text level_label;
    
    public void ChangeStatus(bool complete, int level)
    {
        level_label.text = level.ToString();
    }
}
