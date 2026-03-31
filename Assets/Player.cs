using Mirror.Examples.Common.Controllers.Player;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class Player : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float jumpHeight = 1.5f;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float sensitivity = 180f;
    [SerializeField] private Transform cameraPivot;

    private CharacterController characterController;
    private float verticalVelocity;
    private float yaw;
    private float pitch;

    private float jumpCount;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();

        if (cameraPivot == null && Camera.main != null)
        {
            cameraPivot = Camera.main.transform;
        }

        yaw = transform.eulerAngles.y;

    }

    private void Update()
    {
        Move();
        Look();
    }

    private void Look()
    {
        const float MIN_PITCH = -80.0f;
        const float MAX_PITCH = 80.0f;

        yaw += Input.GetAxis("Mouse X") * sensitivity * Time.deltaTime;
        pitch -= Input.GetAxis("Mouse Y") * sensitivity * Time.deltaTime;
        pitch = Mathf.Clamp(pitch, MIN_PITCH, MAX_PITCH);

        transform.rotation = Quaternion.Euler(0f, yaw, 0f);

        if (cameraPivot != null)
        {
            cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

    }

    private void Move()
    {

        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 inputDirection = new Vector3(horizontal, 0f, vertical).normalized;
        Vector3 worldMove = transform.TransformDirection(inputDirection) * moveSpeed;

        if (characterController.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        if (Input.GetButtonDown("Jump") && jumpCount != 1)
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            jumpCount++;
        }
        if(characterController.isGrounded){
            jumpCount = 0;
        }

        verticalVelocity += gravity * Time.deltaTime;
        worldMove.y = verticalVelocity;

        characterController.Move(worldMove * Time.deltaTime);

    }
}
