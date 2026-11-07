using UnityEngine;
using static InteractorRayCast;
using UnityEngine.Events;

public class InteractableObj : MonoBehaviour, IInteractable
{
    public UnityEvent ThisWillHappenOnInteract;
    public void Interact()
    {
        ThisWillHappenOnInteract.Invoke();
    }
}
