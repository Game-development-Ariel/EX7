using System;

/// <summary>How many things of one kind a task needs under the mattress, for example two cables.</summary>
[Serializable]
public class ItemNeed
{
    public ItemKind kind;
    public int count = 1;
}
