using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections;

using System.Collections.Generic;
using Unity.VisualScripting;
using DG.Tweening;
using System;

using TMPro;
using UnityEditor;

public class IntroSceneCode : MonoBehaviour
{
    [SerializeField] List<Button> buttons = new List<Button>();
    [SerializeField] private Transform level_selector;

    [Header("Settings")]
    [SerializeField] private SettingsHandler settings_handler;
    [SerializeField] Vector3 appear_pos;
    [SerializeField] Vector3 disappear_pos;

    [Header("Player")]
    [SerializeField] private Rigidbody player_rb;

    [Header("Level Selector")]
    [SerializeField] private Animator game_title;
    [SerializeField] private LevelDictionary levels;
    [SerializeField] private TMP_Text level_label;
    public int curr_level = 0;
    string dashes = ".,+-";
    Coroutine type_writer;
    

    void Awake()
    {
        for (int i = 0; i < buttons.Count; i++)
        {
            Button curr_bttn = buttons[i];
            
            IntroButtonBehaviour behaviour = curr_bttn.AddComponent<IntroButtonBehaviour>();
            behaviour.my_animator = curr_bttn.transform.parent.GetComponent<Animator>();
        }

        levels.InitalizeDict();
        player_rb.isKinematic = true;
        
        if (settings_handler == null)
        {
            settings_handler = GameObject.FindAnyObjectByType<SettingsHandler>();
        }

        StartCoroutine(ReleasePlayer());
    }

    IEnumerator ReleasePlayer()
    {
        yield return new WaitForSeconds(0.7f);
        player_rb.isKinematic = false;
        player_rb.position = new Vector3(0f, -10.5f, 4f);
        yield return new WaitForSeconds(6f);
        game_title.Play("Fall");
    }
    
    public void LabelCurrLevel()
    {
        if (settings_handler.settings.animations)
        {
            type_writer = StartCoroutine(TypewriterEffect(levels.pairs[curr_level], level_label));
        }
        else
        {
            level_label.text = levels.pairs[curr_level];
        }
    }

    IEnumerator TypewriterEffect(string text, TMP_Text label)
    {
        string t = "";

        for (int i = 0; i < text.Length; i++)
        {
            char curr = text[i];

            t += curr;
            label.text = t;

            if (dashes.Contains(curr))
            {
                yield return new WaitForSeconds(0.12f);
            }
            else
            {
                yield return new WaitForSeconds(0.07f);
            }
        }

        type_writer = null;
    }

    public void BeginGame()
    {
        GameObject.FindAnyObjectByType<LoadingScreenCore>().LoadScene("SampleScene");
    }

    public void BeginLevelSelect()
    {
        StartCoroutine(DisappearButtons());
    }

    public void BeginLevelDisappear()
    {
        StartCoroutine(ReappearButtons());
    }

    /// <summary>
    /// Forces the buttons to disappear 
    /// <para> Uses DOMove to iterate through each button and re-locate them </para>
    /// </summary>
    /// <returns></returns>
    IEnumerator DisappearButtons()
    {
        if (settings_handler.settings.animations)
        {
            for (int i = 0; i < buttons.Count; i++)
            {
                Transform curr_button = buttons[i].transform;
                curr_button.DOMove(curr_button.position + new Vector3(0f, -300f, 0f), 0.35f).SetEase(Ease.InOutElastic);

                yield return new WaitForSeconds(0.3f);
            }

            level_selector.DOLocalMove(appear_pos, 0.5f).SetEase(Ease.InOutElastic).OnComplete(LabelCurrLevel);
        }
        else
        {
            for (int i = 0; i < buttons.Count; i++)
            {
                Transform curr_button = buttons[i].transform;
                curr_button.position = curr_button.position + new Vector3(0f, -300f, 0f);
            }

            LabelCurrLevel();
            level_selector.localPosition = appear_pos;
        }
    }

    /// <summary>
    /// Forces the buttons to reappear on screen
    /// <para> Uses DOMove to iterate through each button and re-locate them </para>
    /// </summary>
    /// <returns></returns>
    IEnumerator ReappearButtons()
    {
        if (settings_handler.settings.animations)
        {
            level_selector.DOLocalMove(disappear_pos, 0.5f).SetEase(Ease.InOutElastic);
            yield return new WaitForSeconds(0.3f);
            level_label.text = "";
            
            if (type_writer != null)
            {
                StopCoroutine(type_writer);
            }

            for (int i = 0; i < buttons.Count; i++)
            {
                Transform curr_button = buttons[i].transform;
                curr_button.DOMove(curr_button.position + new Vector3(0f, 300f, 0f), 0.35f).SetEase(Ease.InOutElastic);

                yield return new WaitForSeconds(0.3f);
            }
        }
        else
        {
            for (int i = 0; i < buttons.Count; i++)
            {
                Transform curr_button = buttons[i].transform;
                curr_button.position = curr_button.position + new Vector3(0f, 300f, 0f);
            }

            level_label.text = "";
            level_selector.localPosition = disappear_pos;
        }
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}

[Serializable]
public class LevelDictionary
{
    public List<int> indexes = new List<int>();
    public List<string> level_names = new List<string>();
    public Dictionary<int, string> pairs = new Dictionary<int, string>();

    public LevelDictionary(List<int> indexes, List<string> level_names)
    {
        this.indexes = indexes;
        this.level_names = level_names;
    }

    public void InitalizeDict()
    {
        Dictionary<int, string> temp = new Dictionary<int, string>();

        for (int i = 0; i < indexes.Count; i++)
        {
            temp.Add(indexes[i], level_names[i]);
        }

        this.pairs = temp;
    }
}

public class IntroButtonBehaviour : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Animator my_animator;

    public void OnPointerEnter(PointerEventData eventData)
    {
        my_animator.SetBool("Began", true);
        my_animator.SetBool("Outwards", true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        my_animator.SetBool("Outwards", false);
    }
}