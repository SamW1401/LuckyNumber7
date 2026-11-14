
using UnityEngine;
using UnityEngine.InputSystem;

public class pickup : MonoBehaviour
{
    bool holding = false;
    bool canBeHeld = false;
    bool hasBeenThrown = false;

    [SerializeField] float throwForce = 600f;
    [SerializeField] float maxDistanceToGrab = 3f;

    float distance;

    tempParent tempParent;
    Rigidbody rb;
    Vector3 objPos;

    InputAction Grab;
    InputAction Throw;

    [SerializeField] Camera playerCamera;
    [SerializeField] float rayDistance = 3f;

    InteractableObj interactable;
    AudioManager audioManager;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        tempParent = tempParent.Instance;

        Grab = InputSystem.actions.FindAction("Pickup");
        Throw = InputSystem.actions.FindAction("Throw");

        interactable = GetComponent<InteractableObj>();
        audioManager = FindAnyObjectByType<AudioManager>();

        if (playerCamera == null)
            playerCamera = Camera.main;
    }

    void Update()
    {
        if (Grab.WasPressedThisFrame() && !holding)
        {
            RaycastHit hit;

            if (Physics.Raycast(playerCamera.transform.position,
                playerCamera.transform.forward,
                out hit, rayDistance))
            {
                if (hit.transform == transform)
                {
                    if (gameObject.CompareTag("Drink"))
                    {
                        DrinkController drinkStatus = GetComponent<DrinkController>();
                        if (drinkStatus == null || !drinkStatus.isBought)
                        {
                            return;
                        }
                    }

                    distance = Vector3.Distance(
                        transform.position,
                        tempParent.transform.position);

                    if (distance <= maxDistanceToGrab)
                    {
                        holding = true;
                        rb.useGravity = false;
                        rb.detectCollisions = true;
                        interactable.Cannotuse();

                        transform.SetParent(tempParent.transform);
                    }
                }
            }
        }

        if (Grab.WasReleasedThisFrame() && holding)
        {
            onGrabUp();
        }

        if (holding)
        {
            hold();
        }
    }

    void onGrabUp()
    {
        drop();
    }

    void hold()
    {
        distance = Vector3.Distance(
            transform.position,
            tempParent.transform.position);

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        if (Throw.WasPressedThisFrame())
        {
            hasBeenThrown = true;

            transform.SetParent(null);
            rb.useGravity = true;
            rb.AddForce(tempParent.transform.forward * throwForce);

            drop();
        }

        if (distance >= maxDistanceToGrab)
        {
            drop();
        }
    }

    void drop()
    {
        if (holding)
        {
            holding = false;

            objPos = transform.position;
            transform.position = objPos;

            interactable.Canuse();

            transform.SetParent(null);
            rb.useGravity = true;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (hasBeenThrown)
        {
            audioManager.PlaySFX(audioManager.glassBreak);
            Destroy(gameObject);
        }
    }
}

