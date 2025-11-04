using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Cynthia : MonoBehaviour, IIteractable
{

    [Header("Ink JSON")]
    [SerializeField] private TextAsset inkJSONAsset;
    private DialogueManager dialogueManager;

    void Awake()
    {
    }


    void Start()
    {
        dialogueManager = DialogueManager.GetInstance();
    }

    void Update()
    {

    }

    public void Interact()
    {
        dialogueManager.EnterDialogueMode(inkJSONAsset);
    }

    public bool CanInteract()
    {
        return true;
    }
}
