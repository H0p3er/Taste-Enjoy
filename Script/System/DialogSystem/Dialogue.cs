using System.Collections.Generic;
using System;
using UnityEngine;
using Unity.VisualScripting;

#if UNITY_EDITOR
    using UnityEditor;
#endif

using KBCore.Refs;

[CreateAssetMenu(menuName = "ScriptableObjects/List/New Dialogue Manager")]
public class Dialogue : ScriptableObject
{
    public List<DialogueLine> lines;

    DialogueChain dialogueChain;

    private void Awake()
    {
        lines = new List<DialogueLine>();
    }

#if UNITY_EDITOR
    public void OnValidate()
    {
        foreach (DialogueLine line in lines) {
            AssetDatabase.AddObjectToAsset(line,this);
        }    
    }
#endif
    public DialogueChain SetChain(DialogueChain chain) => dialogueChain = chain;

}


public interface IChain<A> where A : IChain<A>
{
    A SetNext(A next);
}

public interface IDialogueChain : IChain<DialogueChain>
{
    public void Process(int dialogueId, Dictionary<int, DialogueLine> dialogMap);
}

public abstract class DialogueChain : IDialogueChain
{
    [SerializeField] protected DialogueChain _next;

    public DialogueChain SetNext(DialogueChain next) => _next = next;

    public virtual void Process(int dialogueId, Dictionary<int, DialogueLine> dialogMap)
    {
        if (!_next.IsUnityNull()) _next.Process(dialogueId, dialogMap);
    }
}

public class OptionalDialogueChain : DialogueChain
{
    public void AddCondtion(ConditionNode<Dialogue> condition, int Id)
    {

    }

    public override void Process(int dialogueId, Dictionary<int, DialogueLine> dialogMap)
    {
        base.Process(dialogueId, dialogMap);
    }

    Dictionary<ConditionNode<DialogueChain>, int> _dictionary;
}



