using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;
using DG.Tweening;
using System;

public class LevelHandler : MonoBehaviour
{
    bool level_frozen = false;
    bool level_flipped = false;
    [SerializeField] private TMP_Text timer_label;
    float time;

    [Header("Component References")]
    [SerializeField] private LoadingScreenCore lsc;
    [SerializeField] private Animator scene_animator;
    [SerializeField] private CollisionCallback complete_level;
    [SerializeField] private CameraController camera_controller;

    [Header("Position Data")]
    [SerializeField] private Vector3 end_pos;
    [SerializeField] private Vector3 cam_pos;

    [Header("Materials")]
    [SerializeField] private Material flipped_color;


    void Start()
    {
        Time.timeScale = 1f;
        camera_controller.LockCamera();
        scene_animator.enabled = false;
        lsc = GameObject.FindAnyObjectByType<LoadingScreenCore>();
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
            camera_controller.UnlockCamera();
            level_flipped = true;
            Time.timeScale = 0f;

            complete_level.transform.localPosition = end_pos;
            complete_level.transform.GetComponent<Renderer>().material = flipped_color;
            scene_animator.Play("FlipLevel");
            StartCoroutine(DelayEnable());
        }
        else
        {
            GameObject.FindAnyObjectByType<LoadingScreenCore>().CompleteLevel();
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
