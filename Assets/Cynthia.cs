using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Cynthia : MonoBehaviour, IIteractable
{

    private bool playerInRange;
    [Header("Ink JSON")]
    [SerializeField] private TextAsset inkJSONAsset;
    private bool isDialogueActive;

    void Awake()
    {
        playerInRange = false;
        isDialogueActive = true;
    }


    void Start()
    {

    }

    void Update()
    {

    }

    public void Interact()
    {
        Debug.Log("Interacting with Cynthia");
    }

    public bool CanInteract()
    {
        return isDialogueActive;
    }
}
