using UnityEngine;
using UnityEngine.InputSystem;

public class InteractorRayCast : MonoBehaviour
{
    public Transform interactSource;
    public float interactRange;

    public float lostTargetDelay = 0.15f;
    float lostTargetTimer;

    InputAction interactButton;
    IInteractable currentInteractable;

    public interface IInteractable
    {

        public void Interact();
        public void Canuse();
        public void Cannotuse();
    }

    void Start()
    {
        interactButton = InputSystem.actions.FindAction("Interact");
    }

    void Update()
    {

        if (interactButton.WasPressedThisFrame())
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


        Ray r2 = new Ray(interactSource.position, interactSource.forward);

        IInteractable newInteractable = null;

        if (Physics.Raycast(r2, out RaycastHit whatwasHit, interactRange))
        {
            whatwasHit.collider.gameObject.TryGetComponent(out newInteractable);
        }

        else
        {
            if (currentInteractable != null)
            {
                lostTargetTimer += Time.deltaTime;

                if (lostTargetTimer >= lostTargetDelay)
                {
                    currentInteractable.Cannotuse();
                    currentInteractable = null;
                }
            }
        }
        if (newInteractable != null)
        {
            lostTargetTimer = 0f;

            if (currentInteractable != newInteractable)
            {
                currentInteractable?.Cannotuse();

                currentInteractable = newInteractable;

                currentInteractable?.Canuse();
            }
        }
    }
}