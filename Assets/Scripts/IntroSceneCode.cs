using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections;

using System.Collections.Generic;
using Unity.VisualScripting;
using DG.Tweening;
using System;

using TMPro;
using UnityEditor.Events;
using UnityEngine.Events;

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

    public void PlayGame()
    {
        AnimateDisappear(BeginGame);
    }

    public void QuitGame()
    {
        AnimateDisappear(delegate {Application.Quit(); } );
    }

    void AnimateDisappear(UnityAction action)
    {
        player_rb.DOMove(player_rb.position + player_rb.linearVelocity * 5f, 0.5f).OnComplete(delegate
        {
            action.Invoke();
        });
    }

    IEnumerator ReleasePlayer()
    {
        yield return new WaitForSeconds(0.7f);
        player_rb.isKinematic = false;
        player_rb.position = new Vector3(-1f, 14.45f, 4f);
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