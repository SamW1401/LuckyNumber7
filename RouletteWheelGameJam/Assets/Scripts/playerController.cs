using UnityEngine;
using UnityEngine.InputSystem;
[RequireComponent(typeof(CharacterController))] 

public class playerController : MonoBehaviour
{
    [SerializeField] float walkSpeed = 5.5f;
    [SerializeField] float runningSpeed = 9f;
    [SerializeField] float jumpForce = 8f;
    [SerializeField] float gravity = 20f;
    [SerializeField] float lookSense = 0.2f;
    [SerializeField] float lookAngleLimit = 90f;

    private Camera m_Camera;
    private CharacterController characterController;

    private InputAction moveInput;

    private InputAction runInput;

    private InputAction jumpInput;
    bool jump = false;
    public bool missingLeg = false;

    float currentMoveSpeed = 0f;
    Vector3 moveDirection = Vector3.zero;
    float lookAngle;

    private void Start()
    {
        m_Camera = GetComponentInChildren<Camera>();
        characterController = GetComponent<CharacterController>();
        moveInput = InputSystem.actions.FindAction("Move");
        runInput = InputSystem.actions.FindAction("Sprint");
        jumpInput = InputSystem.actions.FindAction("Jump");
        jumpInput.started += Jumped;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        currentMoveSpeed = walkSpeed;

    }
    private void Update()
    {
        Vector2 moveVector = moveInput.ReadValue<Vector2>();
        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        if (!characterController.isGrounded) 
        
        
            jump = false;
        
        currentMoveSpeed = runInput.IsPressed()? runningSpeed : walkSpeed;
        HandleMovement(moveVector);
        LookHandler(mouseDelta);

    }
    void HandleMovement(Vector2 moveVector)
    {
        Vector3 forward = transform.TransformDirection(Vector3.forward);
        Vector3 right = transform.TransformDirection(Vector3.right);

        float oldY = moveDirection.y;
        if (missingLeg)
        {
            Vector2 newSpeed = new Vector2(moveVector.y * currentMoveSpeed, moveVector.x * currentMoveSpeed)/2;

            moveDirection = (forward * newSpeed.x) + (right * newSpeed.y);
            moveDirection.y = (jump && characterController.isGrounded) ? jumpForce : oldY;
        }
        if (!missingLeg)
        {
            Vector2 newSpeed = new Vector2(moveVector.y * currentMoveSpeed, moveVector.x * currentMoveSpeed) ;

            moveDirection = (forward * newSpeed.x) + (right * newSpeed.y);
            moveDirection.y = (jump && characterController.isGrounded) ? jumpForce : oldY;
        }
        if (!characterController.isGrounded)
            moveDirection.y -= gravity * Time.deltaTime;




            characterController.Move(moveDirection * Time.deltaTime);
    }
    void Jumped(InputAction.CallbackContext nu11)
    {
        jump = true;
    }

    void LookHandler(Vector2 mouseDelta) 
    {
        lookAngle += -mouseDelta.y * lookSense;
        lookAngle = Mathf.Clamp(lookAngle, -lookAngleLimit , lookAngleLimit);
        m_Camera.transform.localRotation = Quaternion.Euler(lookAngle, 0, 0);
        transform.rotation *= Quaternion.Euler(0, mouseDelta.x * lookSense, 0);
    }
    public void chopLeg()
    {
        missingLeg = true;
    }
    public void giveLeg()
    {
        missingLeg = false;
    }
    public void unlockMouse()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    public void lockMouse() 
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
