using UnityEngine;
using System.Collections;

using System.Collections.Generic;
using DG.Tweening;
using System;

using TMPro;

public class IntroSceneCode : MonoBehaviour
{
    [SerializeField] private Animator scene_animator;

    [Header("Settings")]
    [SerializeField] private SettingsHandler settings_handler;
    [SerializeField] Vector3 appear_pos;
    [SerializeField] Vector3 disappear_pos;

    [Header("Player")]
    [SerializeField] private Rigidbody player_rb;
    [SerializeField] private PlayerCore player_core;

    [Header("Level Selector")]
    [SerializeField] private Animator game_title;
    [SerializeField] private List<LevelData> levels = new List<LevelData>();
    [SerializeField] private List<Animator> created_levels = new List<Animator>();
    [SerializeField] private LevelSphere template_level;
    [SerializeField] private TMP_Text level_label;
    public int curr_level = 0;

    [Header("Teleport Points")]
    [SerializeField] private Transform level_select;
    [SerializeField] private Transform main_screen;
    [SerializeField] private Transform quit_transport;
    

    void Awake()
    {
        player_rb.isKinematic = true;
        
        if (settings_handler == null)
        {
            settings_handler = GameObject.FindAnyObjectByType<SettingsHandler>();
        }

        StartCoroutine(ReleasePlayer());
        StartCoroutine(SpawnLevels());
    }

    public void ToSelector()
    {
        if (player_core.player_state == PlayerStates.FreeMove)
        {
            scene_animator.Play("ToSelector");
            SpitOut(level_select.position, -Vector3.forward * 5f);
        }
    }

    public void ToMain()
    {
        if (player_core.player_state == PlayerStates.FreeMove)
        {
            scene_animator.Play("ToMain");
            SpitOut(main_screen.position, Vector3.forward * 5f);
        }
    }

    public void QuitGame()
    {
        SpitOut(quit_transport.position, Vector3.forward * 5f);
    }


    IEnumerator DelayRelease(Vector3 dir)
    {
        yield return new WaitForSeconds(0.5f);
        player_core.player_state = PlayerStates.FreeMove;
        player_rb.AddForce(dir * 8f, ForceMode.VelocityChange);
    }

    void SpitOut(Vector3 point, Vector3 dir)
    {
        player_core.player_state = PlayerStates.Frozen;
        player_rb.DOMove(point + dir, 0.5f).OnComplete(delegate
        {
            player_rb.AddForce(dir * 8f, ForceMode.VelocityChange);
            StartCoroutine(DelayRelease(dir));
        });
    }

    IEnumerator ReleasePlayer()
    {
        yield return new WaitForSeconds(0.7f);
        player_rb.isKinematic = false;
        player_rb.position = new Vector3(-1f, 14.45f, 4f);
    }

    public void BeginGame()
    {
        GameObject.FindAnyObjectByType<LoadingScreenCore>().LoadScene("Level1");
    }

    IEnumerator SpawnLevels()
    {
        for (int i = 0; i < levels.Count; i++)
        {
            LevelData curr = levels[i];
            LevelSphere new_sphere = Instantiate(template_level);

            new_sphere.transform.SetParent(null);
            new_sphere.my_animator.Play("Sink");
            new_sphere.ChangeStatus(curr.completed, curr.index);


            yield return new WaitForSeconds(0.5f);
        }
    }
}


[Serializable]
public class LevelData
{
    public string level_name;
    public int index;
    public bool completed;

    public LevelData(string level_name, int index, bool completed)
    {
        this.level_name = level_name;
        this.completed = completed;
    }
}