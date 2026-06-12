using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpHeight = 2f;
    public float gravity = -9.81f;

    [Header("Referensi")]
    [SerializeField] private Camera playerCamera;
    public CharacterController controller;

    [Header("Look Settings")]
    [SerializeField] private float mouseSensitivity     = 2.0f;
    [SerializeField] private float maxLookAngle         = 80f;

    [Header("Smoothing Settings")]
    [SerializeField] private float smoothTime = 0.05f; 

    [Header("POV Settings (FPP/TPP)")]
    [SerializeField] private Transform fppCameraPosition; 
    [SerializeField] private Vector3 tppOffset = new Vector3(0f, 2f, -4f); 
    [SerializeField] private bool isFirstPerson = true;

    private float _targetXRotation;
    private float _targetYRotation;
    private float _currentXRotation;
    private float _currentYRotation;
    private float _xRotationVelocity; 
    private float _yRotationVelocity;

    private Vector3 velocity;
    private bool isGrounded;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        _targetYRotation = transform.eulerAngles.y;
        _currentYRotation = _targetYRotation;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            isFirstPerson = !isFirstPerson;
        }

        isGrounded = controller.isGrounded;

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; 
        }
    
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;
        controller.Move(move * moveSpeed * Time.deltaTime);

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    // atur posisi & rotasi kamera 
    private void LateUpdate()
    {
        HandleLook();
        UpdateCameraPosition();
    }

    private void HandleLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        _targetXRotation -= mouseY;
        _targetXRotation = Mathf.Clamp(_targetXRotation, -maxLookAngle, maxLookAngle);
        _targetYRotation += mouseX;

        _currentXRotation = Mathf.SmoothDamp(_currentXRotation, _targetXRotation, ref _xRotationVelocity, smoothTime);
        _currentYRotation = Mathf.SmoothDamp(_currentYRotation, _targetYRotation, ref _yRotationVelocity, smoothTime);

        transform.rotation = Quaternion.Euler(0f, _currentYRotation, 0f);
    }

    private void UpdateCameraPosition()
    {
        if (isFirstPerson)
        {
            if (fppCameraPosition != null)
            {
                playerCamera.transform.position = fppCameraPosition.position;
            }
            else
            {
                playerCamera.transform.position = transform.position + new Vector3(0f, 1.2f, 0f);
            }

            playerCamera.transform.rotation = Quaternion.Euler(_currentXRotation, _currentYRotation, 0f);
        }
        else
        {
            Quaternion targetRotation = Quaternion.Euler(_currentXRotation, _currentYRotation, 0f);
            Vector3 targetPosition = transform.position + (targetRotation * tppOffset);

            playerCamera.transform.position = targetPosition;
            playerCamera.transform.rotation = targetRotation;
        }
    }
}