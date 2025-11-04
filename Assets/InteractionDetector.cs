using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class InteractionDetector : MonoBehaviour
{

    IIteractable interactableInRange = null;
    // Start is called before the first frame update
    void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Trigger entered");
        if (collision.TryGetComponent(out IIteractable ic) && ic.CanInteract())
        {
            interactableInRange = ic;
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        Debug.Log("Trigger exited");
        if (collision.TryGetComponent(out IIteractable ic) && interactableInRange == ic)
        {
            interactableInRange = null;
        }
    }

    public void Interact(InputAction.CallbackContext context)
    {
        Debug.Log("Interaction input detected");
        if (context.performed)
        {
            Debug.Log("Attempting to interact", interactableInRange as Object);
            interactableInRange?.Interact();
        }
    }
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}
