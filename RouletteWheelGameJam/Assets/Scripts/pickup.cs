using UnityEngine;
using UnityEngine.InputSystem;
public class pickup : MonoBehaviour
{
    bool holding = false;

    [SerializeField] float throwForce = 600f;
    [SerializeField] float maxDistanceToGrab = 3f;
    float distance;

    tempParent tempParent;
    Rigidbody rb;
    Vector3 objPos;

    InputAction Grab;
    InputAction Throw;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        tempParent = tempParent.Instance;
        Grab = InputSystem.actions.FindAction("Pickup");
        Throw = InputSystem.actions.FindAction("Throw");
    }

    // Update is called once per frame
    void Update()
    {
        
        
        if (Grab.WasReleasedThisFrame())
        {
            
            

                onGrabUp(); 
            
        }
        if (holding)
        {
            hold();
        }
    }

    void OnMouseOver()
    {
        if(tempParent != null)
        {
            if (Grab.WasPressedThisFrame())
            {
                distance = Vector3.Distance(this.transform.position, tempParent.transform.position);
                if (distance <= maxDistanceToGrab)
                {
                    holding = true;
                    rb.useGravity = false;
                    rb.detectCollisions = true;
                    this.transform.SetParent(tempParent.transform);
                }
            }
        }
        else
        {
            Debug.Log("noTempParent");
        }
            

        
    }
    void onGrabUp()
    {
        drop();
    }
    private void OnMouseExit()
    {
        drop();
    }
    void hold()
    {
        distance = Vector3.Distance(this.transform.position, tempParent.transform.position);
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        if (Throw.IsPressed()) 
        {
            rb.AddForce(tempParent.transform.forward* throwForce);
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
            objPos = this.transform.position;
            this.transform.position = objPos;
            this.transform.SetParent(null);
            rb.useGravity = true;

        }
    }
}
