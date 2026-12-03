using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using System;
using TMPro;

public class IntroSceneCode : MonoBehaviour
{
    [SerializeField] private Animator pipe_animator;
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

    [Header("Transform References")]
    [SerializeField] private Transform main_cam;
    [SerializeField] private Transform cmain_point;
    [SerializeField] private Transform clevels_point; // Camera point to see levels 
    [SerializeField] private Transform ctimes_point; // Camera point for times;

    [Header("Teleport Points")]
    [SerializeField] private Transform level_select;
    [SerializeField] private Transform main_screen;
    [SerializeField] private Transform times_transport;
    [SerializeField] private Transform main_time_transport;

    [Header("Materials")]
    [SerializeField] private Material completed;
    [SerializeField] private Material playable;
    [SerializeField] private Material unplayable;

    [Header("Fastest Times")]
    [SerializeField] private TMP_Text times_display;
    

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
        LoadTimes();
    }

    void Start()
    {
        StartCoroutine(SpawnLevels());
    }

    public void ToSelector()
    {
        if (player_core.player_state == PlayerStates.FreeMove)
        {
            main_cam.DOMove(clevels_point.position, 1f).SetUpdate(true);
            SpitOut(level_select.position, -Vector3.right);
        }
    }

    public void ToMain()
    {
        if (player_core.player_state == PlayerStates.FreeMove)
        {
            main_cam.DOMove(cmain_point.position, 1f).SetUpdate(true);
            SpitOut(main_screen.position, Vector3.right);
        }
    }

    public void TimesToMain() // Please do not use code like this in a real game, ideally my system is more modular and I don't need to code like this
    {
        if (player_core.player_state == PlayerStates.FreeMove)
        {
            main_cam.DOMove(cmain_point.position, 1f).SetUpdate(true);
            SpitOut(main_time_transport.position, -Vector3.right);
        }
    }

    public void ToTimes()
    {
        if (player_core.player_state == PlayerStates.FreeMove)
        {
            main_cam.DOMove(ctimes_point.position, 1f).SetUpdate(true);
            SpitOut(times_transport.position, Vector3.right);
        }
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
        pipe_animator.Play("Release");
        yield return new WaitForSeconds(0.7f);

        player_core.player_state = PlayerStates.FreeMove;
        player_rb.isKinematic = false;
        player_rb.position = new Vector3(-1f, 14.45f, 4f);

        try
        {
            GameObject.FindAnyObjectByType<AudioHandler>().PlaySFX(Camera.main.transform.position, "PipeRelease");
        }
        catch (Exception)
        {
            
        }
    }

    void LoadTimes()
    {
        string text = "";
        int levels = 3;

        for (int i = 0; i < levels; i++)
        {
            float best_time = PlayerPrefs.GetFloat("Level" + i);

            if (best_time > 0)
            {
                text += "Level" + i + ": " + best_time + "\n";
            }
            else
            {
                text += "Level" + i + ": null \n";
            }
        }

        times_display.text = text;
    }

    IEnumerator SpawnLevels()
    {
        yield return new WaitForSeconds(0.3f);
        for (int i = 0; i < levels.Count; i++)
        {
            LevelData curr = levels[i];
            LevelSphere new_sphere = Instantiate(template_level);
            Material t = completed;

            new_sphere.transform.SetParent(null);
            new_sphere.my_animator.Play("Sink");
            

            if (level_index > curr.index)
            {
                new_sphere.coll_cb.on_coll.AddListener(delegate {BeginTargetLevel(new_sphere.transform, 0, curr.level_name);});
                t = completed;
            }
            else if (level_index < curr.index)
            {
                new_sphere.coll_cb.enabled = false;
                t = unplayable;
            }

            if (level_index == curr.index)
            {
                new_sphere.coll_cb.on_coll.AddListener(delegate {BeginTargetLevel(new_sphere.transform, curr.index, curr.level_name);});
                t = playable;
            }

            new_sphere.ChangeStatus(t, curr.index);

            yield return new WaitForSeconds(0.5f);
        }
    }

    public void BeginTargetLevel(Transform my_ball, int index, string scene_name)
    {
        StartCoroutine(LerpBall(my_ball, index, scene_name));
    }

    IEnumerator LerpBall(Transform ball, int index, string scene_name)
    {
        float frames = 0;
        float max_frames = 120f;
        float div = 0;

        scene_animator.enabled = false;

        Time.timeScale = 0f;

        while (frames < max_frames)
        {
            frames++;
            div = frames / max_frames;
            
            player_rb.transform.position = Vector3.Lerp(player_rb.transform.position, ball.position, div);
            player_rb.transform.localScale = Vector3.Lerp(player_rb.transform.localScale, new Vector3(0.2f, 0.2f, 0.2f), div);
            yield return null;
        }
        
        main_cam.DOMove(ball.position, 2f).SetUpdate(true);
        main_cam.DOLookAt(ball.position, 0.5f).SetUpdate(true);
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