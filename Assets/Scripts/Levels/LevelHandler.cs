using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;
using System;

public class LevelHandler : MonoBehaviour
{

    [Header("States")]
    bool level_frozen = false;
    bool level_flipped = false;
    [SerializeField] private TMP_Text timer_label;
    [SerializeField] private string anim_name;
    float time;

    [Header("Player")]
    [SerializeField] private Rigidbody player_rb;
    [SerializeField] private PlayerCore player_core;

    [Header("Animations")]
    [SerializeField] private Animator pipe_animator;
    [SerializeField] private Animator level_ball;

    [Header("Component References")]
    [SerializeField] private LoadingScreenCore lsc;
    [SerializeField] private Animator scene_animator;
    [SerializeField] private CollisionCallback complete_level;
    [SerializeField] private CameraController camera_controller;

    [Header("Position Data")]
    [SerializeField] private Vector3 end_pos;
    [SerializeField] private Transform spawn_pos;

    void Awake()
    {
        level_frozen = true;
        scene_animator.enabled = false;
        player_rb.transform.position = spawn_pos.transform.position;
        player_rb.isKinematic = true;
        UpdateTimer("Get Ready...");
    }
    void Start()
    {
        Time.timeScale = 1f;
        lsc = GameObject.FindAnyObjectByType<LoadingScreenCore>();

        StartCoroutine(ReleasePlayer());
    }

    IEnumerator ReleasePlayer()
    {
        yield return new WaitForSeconds(1f);
        pipe_animator.Play("Release");
        yield return new WaitForSeconds(0.7f);

        player_rb.isKinematic = false;
        player_core.player_state = PlayerStates.FreeMove;
        player_rb.linearVelocity = new Vector3(15f, 0f, 0f);
        level_frozen = false;
        GameObject.FindAnyObjectByType<AudioHandler>().PlaySFX(Camera.main.transform.position, "PipeRelease");
    }

    void Update()
    {
        if (level_frozen) return;
        time += Time.deltaTime;
        UpdateTimer((Mathf.Round(time * 1000f) / 1000f).ToString());
    }

    public void CheckLevelStatus()
    {
        complete_level.enabled = false;

        if (!level_flipped)
        {
            EnableAnimator();
            level_ball.Play("Flip");
         //   camera_controller.UnlockCamera();
            level_flipped = true;
            player_rb.linearVelocity = Vector3.zero;
            Time.timeScale = 0f;

            complete_level.transform.localPosition = end_pos;
            scene_animator.Play(anim_name);
            StartCoroutine(DelayEnable());
        }
        else
        {
            level_frozen = true;
            CheckTime();
            lsc.CompleteLevel();
            GameObject.FindAnyObjectByType<AudioHandler>().PlaySFX(Camera.main.transform.position, "Win");
        }
    }

    void CheckTime()
    {
        string curr_scene = SceneManager.GetActiveScene().name;
        float best_time = PlayerPrefs.GetFloat(curr_scene);

        if (best_time < time)
        {
            PlayerPrefs.SetFloat(curr_scene, time);
        }
    }

    void EnableAnimator()
    {
        scene_animator.enabled = true;
    }

    public void DisableAnimator()
    {
        Time.timeScale = 1f;
        scene_animator.enabled = false;
    }

    IEnumerator DelayEnable()
    {
        yield return new WaitForSeconds(1f);
        complete_level.enabled = false;
    }

    void UpdateTimer(string text)
    {
        timer_label.text = text;
    }
    public void RestartLevel()
    {
        try
        {
            lsc.LoadScene(SceneManager.GetActiveScene().name);
        }
        catch (Exception)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
