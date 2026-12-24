using Unity.Cinemachine;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] CinemachineCamera playerCamera;
    [SerializeField] CapsuleCollider playerCollider;
    [SerializeField] float walkSpeed = 6f;
    [SerializeField] float runSpeed = 12f;
    [SerializeField] float jumpPower = 7f;
    [SerializeField] float gravity = 10f;
    [SerializeField] float lookSpeed = 2f;
    [SerializeField] float lookYLimit = 45f;
    [SerializeField] float defaultHeight = 2f;
    [SerializeField] float crouchHeight = 1f;
    [SerializeField] float crouchSpeed = 3f;

    private Vector3 moveDirection = Vector3.zero;
    private float rotationX = 0;

    [HideInInspector]
    public CharacterController playerCharacterController;

    private bool canMove = true;
    private bool crouched = false;

    void Start()
    {
        playerCharacterController = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        Vector3 forward = transform.TransformDirection(Vector3.forward);
        Vector3 right = transform.TransformDirection(Vector3.right);

        bool isRunning = Input.GetKey(KeyCode.LeftShift);

        float movementDirectionY = moveDirection.y;
        Vector3 horizontalMovement = (forward * Input.GetAxis("Vertical")) + (right * Input.GetAxis("Horizontal"));
        horizontalMovement = Vector3.ClampMagnitude(horizontalMovement, 1f);
        float currentSpeed = isRunning ? runSpeed : walkSpeed;

        moveDirection = canMove ? horizontalMovement * currentSpeed : Vector3.zero;

        if (Input.GetKey(KeyCode.Space) && canMove && playerCharacterController.isGrounded)
        {
            moveDirection.y = jumpPower;
        }
        else
        {
            moveDirection.y = movementDirectionY;
        }

        if (!playerCharacterController.isGrounded)
        {
            moveDirection.y -= gravity * Time.deltaTime;
        }

        if (Input.GetKeyDown(KeyCode.C) && canMove)
        {
            if (crouched == false)
            {
                crouched = true;
                playerCollider.height = crouchHeight;
                playerCharacterController.height = crouchHeight;
                walkSpeed = crouchSpeed;
                runSpeed = crouchSpeed;
            }
            else
            {
                crouched = false;
                playerCollider.height = defaultHeight;
                playerCharacterController.height = defaultHeight;
                walkSpeed = 3f;
                runSpeed = 5.5f;
            }
        }

        playerCharacterController.Move(moveDirection * Time.deltaTime);

        if (canMove)
        {
            rotationX += -Input.GetAxis("Mouse Y") * lookSpeed;
            rotationX = Mathf.Clamp(rotationX, -lookYLimit, lookYLimit);
            playerCamera.transform.localRotation = Quaternion.Euler(rotationX, 0, 0);
            transform.rotation *= Quaternion.Euler(0, Input.GetAxis("Mouse X") * lookSpeed, 0);
        }
    }
}