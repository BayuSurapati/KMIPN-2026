using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

[RequireComponent(typeof(CharacterController))]
public class M_EndlessPlayerForward : MonoBehaviour
{
    public float forwardSpeed = 8f;
    public float sideSpeed = 6f;
    public float minX = -6f;
    public float maxX = 6f;
    public float jumpHeight = 1.8f;
    public float gravity = -25f;

    [Header("Camera Tilt")]
    public CinemachineVirtualCamera virtualCamera;
    public float maxTilt = 10f;
    public float tiltSmoothSpeed = 8f;

    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;
    private float currentTilt = 0f;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        HandleJump();

        float horizontalInput = GetHorizontalInput();
        float sideDelta = horizontalInput * sideSpeed * Time.deltaTime;

        MovePlayer(sideDelta);
        HandleCameraTilt(horizontalInput);
    }

    float GetHorizontalInput()
    {
        float h = 0f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) h = -1f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) h = 1f;
        return h;
    }

    void HandleJump()
    {
        isGrounded = controller.isGrounded;

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        if (Input.GetKeyDown(KeyCode.W) && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }

    void MovePlayer(float sideDelta)
    {
        Vector3 nextPos = transform.position + new Vector3(sideDelta, 0f, 0f);
        nextPos.x = Mathf.Clamp(nextPos.x, minX, maxX);
        float appliedSide = nextPos.x - transform.position.x;

        Vector3 move = new Vector3(appliedSide, 0f, forwardSpeed * Time.deltaTime);

        velocity.y += gravity * Time.deltaTime;
        move.y = velocity.y * Time.deltaTime;

        controller.Move(move);
    }

    void HandleCameraTilt(float horizontalInput)
    {
        if (virtualCamera == null) return;

        float targetTilt = -horizontalInput * maxTilt;
        currentTilt = Mathf.Lerp(currentTilt, targetTilt, tiltSmoothSpeed * Time.deltaTime);

        LensSettings lens = virtualCamera.m_Lens;
        lens.Dutch = currentTilt;
        virtualCamera.m_Lens = lens;
    }
}