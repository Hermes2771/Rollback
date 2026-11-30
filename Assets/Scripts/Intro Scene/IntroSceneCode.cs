using UnityEngine;
using System.Collections;

using System.Collections.Generic;
using DG.Tweening;
using System;

using TMPro;
using Unity.VisualScripting;
using UnityEditor.SearchService;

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
    [SerializeField] private LevelSphere template_level;
    [SerializeField] private TMP_Text level_label;
    public int level_index = 1;

    [Header("Teleport Points")]
    [SerializeField] private Transform level_select;
    [SerializeField] private Transform main_screen;
    [SerializeField] private Transform quit_transport;

    [Header("Materials")]
    [SerializeField] private Material completed;
    [SerializeField] private Material playable;
    [SerializeField] private Material unplayable;
    

    void Awake()
    {
        player_rb.isKinematic = true;

        int curr_level = PlayerPrefs.GetInt("CurrLevel");
        level_index = curr_level;

        if (curr_level == 0)
        {
            PlayerPrefs.SetInt("CurrLevel", 1);
            level_index = 1;
        }
        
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
            SpitOut(level_select.position, -Vector3.right);
        }
    }

    public void ToMain()
    {
        if (player_core.player_state == PlayerStates.FreeMove)
        {
            scene_animator.Play("ToMain");
            SpitOut(main_screen.position, Vector3.right);
        }
    }

    public void QuitGame()
    {
        SpitOut(quit_transport.position, Vector3.right);
    }


    IEnumerator DelayRelease(Vector3 dir)
    {
        yield return null;
        player_rb.linearVelocity = dir * 15f;
        Debug.DrawRay(player_rb.position, dir * 50f, Color.red, 45f); // 

        yield return new WaitForSeconds(0.5f);
        player_core.player_state = PlayerStates.FreeMove;
    }

    void SpitOut(Vector3 point, Vector3 dir)
    {
        player_rb.isKinematic = true;
        player_core.player_state = PlayerStates.Frozen;
        player_rb.DOMove(point + dir, 0.5f).OnComplete(delegate
        {
            player_rb.isKinematic = false;
            StartCoroutine(DelayRelease(dir));
          //  player_rb.AddForce(dir * Time.deltaTime * 5f, ForceMode.VelocityChange);
        });
    }

    IEnumerator ReleasePlayer()
    {
        scene_animator.Play("PipeReleaseBall");
        yield return new WaitForSeconds(0.7f);
        player_rb.isKinematic = false;
        player_rb.position = new Vector3(-1f, 14.45f, 4f);
    }

    IEnumerator SpawnLevels()
    {
        for (int i = 0; i < levels.Count; i++)
        {
            LevelData curr = levels[i];
            LevelSphere new_sphere = Instantiate(template_level);
            Material t = completed;

            new_sphere.transform.SetParent(null);
            new_sphere.my_animator.Play("Sink");
            

            if (level_index > curr.index)
            {
                new_sphere.coll_cb.on_coll.AddListener(delegate {BeginTargetLevel(0, curr.level_name);});
                t = completed;
            }
            else if (level_index < curr.index)
            {
                new_sphere.coll_cb.enabled = false;
                t = unplayable;
            }

            if (level_index == curr.index)
            {
                new_sphere.coll_cb.on_coll.AddListener(delegate {BeginTargetLevel(curr.index, curr.level_name);});
                t = playable;
            }

            new_sphere.ChangeStatus(t, curr.index);

            yield return new WaitForSeconds(0.5f);
        }
    }

    public void BeginTargetLevel(int index, string scene_name)
    {
        GameObject.FindAnyObjectByType<LoadingScreenCore>().LoadLevel(index, scene_name);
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