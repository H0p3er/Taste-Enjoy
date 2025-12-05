using System.Collections;
using TMPro;
using UnityEngine;

public class DialogueUI : MonoBehaviour
{
    public TextMeshProUGUI speakerText;
    public TextMeshProUGUI dialogueText;
    public GameObject dialoguePanel;

    private Dialogue currentDialogue;
    private int currentLineIndex;

    public float typingSpeed = 0.02f;
    private Coroutine typingCoroutine;

    private void Awake()
    {
        
    }

    public void StartDialogue(Dialogue dialogue)
    {
        dialoguePanel.SetActive(true);
        currentDialogue = dialogue;
        currentLineIndex = 0;
        ShowLine();
    }

    public void NextLine()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            dialogueText.text = currentDialogue.lines[currentLineIndex].sentence;
            typingCoroutine = null;
            return;
        }

        currentLineIndex++;
        if (currentLineIndex < currentDialogue.lines.Capacity)
        {
            ShowLine();
        }
        else
        {
            EndDialogue();
        }
    }

    void ShowLine()
    {
        DialogueLine line = currentDialogue.lines[currentLineIndex];
 /*       speakerText.text = line.character.name;*/
        typingCoroutine = StartCoroutine(TypeSentence(line.sentence));
    }

    IEnumerator TypeSentence(string sentence)
    {
        dialogueText.text = "";
        foreach (char c in sentence)
        {
            dialogueText.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }
        typingCoroutine = null;
    }

    void EndDialogue()
    {
        dialoguePanel.SetActive(false);
    }
}

public class DialogueTrigger : MonoBehaviour
{
    public Dialogue dialogue;
    public DialogueUI dialogueUI;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            dialogueUI.StartDialogue(dialogue);
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            dialogueUI.NextLine();
        }
    }
}