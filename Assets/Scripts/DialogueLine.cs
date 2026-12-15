using System;
using UnityEngine;

[Serializable]
public class DialogueLine
{
    public string speaker;
    public bool isPlayerLine;

    [TextArea(2, 5)]
    public string text;
}
