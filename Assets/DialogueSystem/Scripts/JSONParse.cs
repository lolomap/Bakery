using System;
using System.Collections.Generic;

[Serializable]
public class DialogueOption
{
    public string text;
    public int nextId;
}

[Serializable]
public class DialogueEntry
{
    public int id;
    public string character;
    public string text;
    public string characterImage;
    public List<DialogueOption> options;
}

[Serializable]
public class DialogueData
{
    public List<DialogueEntry> dialogues;
}
