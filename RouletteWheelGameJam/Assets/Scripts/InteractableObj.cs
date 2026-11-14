using UnityEngine;
using static InteractorRayCast;
using UnityEngine.Events;
using UnityEditor;
using Unity.VisualScripting;

public class InteractableObj : MonoBehaviour, IInteractable
{
    private GameObject player;
    private GameObject CurrentButton;
    public GameObject interactButton;
    public UnityEvent ThisWillHappenOnInteract;

    bool activeInteract = false;
    public void Interact()
    {
        ThisWillHappenOnInteract.Invoke();
    }
    public void Canuse()
    {
        if (!activeInteract)
        {
            activeInteract = true;
            CurrentButton = Instantiate(interactButton, this.transform.position, Quaternion.identity);
        }

    }
    public void Cannotuse()
    {
        activeInteract = false;
        Destroy(CurrentButton);
    }
    private void OnMouseOver()
    {
        
            
            
        

    }
    private void OnMouseExit()
    {

        activeInteract = false;
           
        

    }
    private void Update()
    {
        if(player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player");
        }


        if (CurrentButton != null && player != null)
        {
            Vector3 direction = player.transform.position - CurrentButton.transform.position;

            direction.y = 0;

            if (direction != Vector3.zero)
            {
                float yRotation = Quaternion.LookRotation(-direction).eulerAngles.y;

                Vector3 currentRotation = CurrentButton.transform.eulerAngles;
                currentRotation.y = yRotation;

                CurrentButton.transform.eulerAngles = currentRotation;
            }
        }

    }
}
