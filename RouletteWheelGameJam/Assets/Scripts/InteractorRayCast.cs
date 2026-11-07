using UnityEngine;
using UnityEngine.InputSystem;

public class InteractorRayCast : MonoBehaviour
{
    public Transform interactSource;
    public float interactRange;
    InputAction interactButton;

    public interface IInteractable
    {
        public void Interact();
    }
    void Start()
    {
        interactButton = InputSystem.actions.FindAction("Interact");
    }

    
    void Update()
    {
        if (interactButton.IsPressed())
        {
            Ray r = new Ray(interactSource.position, interactSource.forward);
            if (Physics.Raycast(r, out RaycastHit hitInfo, interactRange))
            {
                if (hitInfo.collider.gameObject.TryGetComponent(out IInteractable interactObj))
                {
                    interactObj.Interact();
                }
            }
        }
        
    }
}
