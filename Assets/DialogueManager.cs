using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Ink.Runtime;
using UnityEngine.InputSystem;

public class DialogueManager : MonoBehaviour
{
    [Header("Dialogue UI Elements")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TextMeshProUGUI dialogueText;
    private static DialogueManager instance;
    private Story currentStory;
    private bool isDialogueActive = false;

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogWarning("Multiple instances of DialogueManager detected. There should only be one instance at a time.");
        }
        instance = this;
    }
    // Start is called before the first frame update
    void Start()
    {
        dialoguePanel.SetActive(false);
        isDialogueActive = false;
    }

    public static DialogueManager GetInstance()
    {
        if (instance == null)
        {
            instance = FindObjectOfType<DialogueManager>();
        }
        return instance;
    }

    public void Continue(InputAction.CallbackContext context)
    {
        if (!isDialogueActive)
        {
            return;
        }
        if (context.performed)
        {
            ContinueStory();
        }
    }

    public void EnterDialogueMode(TextAsset inkJSON)
    {
        currentStory = new Story(inkJSON.text);
        isDialogueActive = true;
        dialoguePanel.SetActive(true);
        ContinueStory();
    }

    private void ExitDialogueMode()
    {
        isDialogueActive = false;
        dialoguePanel.SetActive(false);
        dialogueText.text = "";
        currentStory = null;
    }

    private void ContinueStory()
    {
        if (currentStory.canContinue)
        {
            dialogueText.text = currentStory.Continue();
        }
        else
        {
            ExitDialogueMode();
        }
    }
}
