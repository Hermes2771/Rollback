using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class LevelHandler : MonoBehaviour
{
    bool level_frozen = false;
    [SerializeField] private TMP_Text timer_label;
    float time;

    [Header("Component References")]
    [SerializeField] private LoadingScreenCore lsc;

    void Awake()
    {
        lsc = GameObject.FindAnyObjectByType<LoadingScreenCore>();
    }

    void Update()
    {
        if (level_frozen) return;
        time += Time.deltaTime;
        UpdateTimer(Mathf.Round((time / 60)) + ":" + (Mathf.Round(time)) + ":" + (Mathf.Round(time * 1000f) / 1000f).ToString().Split(".")[1]);
    }

    void UpdateTimer(string text)
    {
        timer_label.text = text;
    }
    public void RestartLevel()
    {
        lsc.LoadScene(SceneManager.GetActiveScene().name);
    }
}
