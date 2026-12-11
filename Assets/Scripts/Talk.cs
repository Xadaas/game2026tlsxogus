using System.Collections.Generic;
using UnityEngine;

public class Talk : MonoBehaviour
{
    public DialogueLine[] lines;
    public GameObject prompt;
    public DialogueBox dialogueBox;

    private readonly HashSet<Collider2D> playerColliders = new();

    private void Awake()
    {
        SetPrompt(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isActiveAndEnabled || dialogueBox == null ||
            other.GetComponentInParent<TopDownPlayer>() == null)
        {
            return;
        }

        if (playerColliders.Add(other) && playerColliders.Count == 1)
        {
            dialogueBox.RegisterTalk(this);
            SetPrompt(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (playerColliders.Remove(other) && playerColliders.Count == 0)
        {
            EndContact();
        }
    }

    private void OnDisable()
    {
        playerColliders.Clear();
        EndContact();
    }

    private void EndContact()
    {
        if (dialogueBox != null)
        {
            dialogueBox.UnregisterTalk(this);
        }

        SetPrompt(false);
    }

    private void SetPrompt(bool visible)
    {
        if (prompt != null && prompt.transform != transform && !transform.IsChildOf(prompt.transform))
        {
            prompt.SetActive(visible);
        }
    }
}
