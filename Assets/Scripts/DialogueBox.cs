using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class DialogueBox : MonoBehaviour
{
    public GameObject panel;
    public TMP_Text nameText;
    public TMP_Text bodyText;
    [SerializeField] private UnityEngine.UI.Image playerPortrait;

    public bool isOpen { get; private set; }

    private readonly List<Talk> nearbyTalks = new();
    private DialogueLine[] lines;
    private int index;

    private void Awake()
    {
        if (panel == null || nameText == null || bodyText == null)
        {
            Debug.LogError("DialogueBox: Assign Panel, Name Text and Body Text in the Inspector.", this);
            enabled = false;
            return;
        }

        if (panel.transform == transform || transform.IsChildOf(panel.transform))
        {
            Debug.LogError("DialogueBox: Place this component on an object outside the dialogue panel.", this);
            enabled = false;
            return;
        }

        panel.SetActive(false);
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || !keyboard.eKey.wasPressedThisFrame)
        {
            return;
        }

        if (isOpen)
        {
            Next();
        }
        else if (nearbyTalks.Count > 0)
        {
            Talk talk = nearbyTalks[nearbyTalks.Count - 1];
            if (talk != null)
            {
                Show(talk.lines);
            }
        }
    }

    public void Show(DialogueLine[] newLines)
    {
        if (!isActiveAndEnabled || newLines == null || newLines.Length == 0)
        {
            return;
        }

        lines = newLines;
        index = 0;
        isOpen = true;
        ShowLine();
        panel.SetActive(true);
    }

    internal void RegisterTalk(Talk talk)
    {
        nearbyTalks.Add(talk);
    }

    internal void UnregisterTalk(Talk talk)
    {
        nearbyTalks.Remove(talk);
    }

    private void ShowLine()
    {
        DialogueLine line = lines[index];
        nameText.text = line?.speaker ?? string.Empty;
        bodyText.text = line?.text ?? string.Empty;

        if (playerPortrait != null)
        {
            playerPortrait.enabled = line?.isPlayerLine == true;
        }
    }

    private void Next()
    {
        index++;
        if (index < lines.Length)
        {
            ShowLine();
        }
        else
        {
            isOpen = false;
            panel.SetActive(false);
        }
    }
}
