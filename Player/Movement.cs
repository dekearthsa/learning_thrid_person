using System;
using Unity.Collections;
using UnityEngine;

public class Movement : MonoBehaviour
{

    private CharacterController charcacterController;
    private float verticalVelocity;   // เก็บ Y ใน world-space ตลอด
    private Camera mainCamera;

    [Header("Player Control")]
    [SerializeField] private float playerSpeed = 2.0f;
    [SerializeField] private float jumpHeight = 5f;
    [SerializeField] private float gravityValue = 9.81f;
    [Header("Aim control")]
    // [SerializeField] private Transform aimObject;
    [Header("Camera Control")]
    [SerializeField] private float cameraSensitivity = 5f;
    [Header("Mouse cursor setting")]
    [SerializeField] private bool mouseCursorHide = true;

    // public float mouseX, mouseY;

    void Start()
    {
        charcacterController = gameObject.AddComponent<CharacterController>();
        mainCamera = Camera.main;
        // Cursor.visible = mouseCursorHide;
        Cursor.lockState = CursorLockMode.Locked;
    }


    void Update()
    {
        CalculateCameraMovement();
        MoveHorizontal();
        HandleJumpAndGravity();
        SettingMouseCursor();
    }

    private void SettingMouseCursor()
    {
        if (Input.GetKeyDown(KeyCode.V))
        {
            if (mouseCursorHide){
                mouseCursorHide = false;
                Cursor.lockState = CursorLockMode.None;
            
            };
            mouseCursorHide = true;
            Cursor.lockState = CursorLockMode.Locked;
        }
    }

    void MoveHorizontal()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        // ด้านข้างเป็น local → แปลงเป็น world
        Vector3 moveXZ = transform.TransformDirection(new Vector3(h, 0, v)) * playerSpeed;

        // รวมแนวตั้งที่คำนวณแยกไว้
        Vector3 finalMove = moveXZ;
        finalMove.y = verticalVelocity;

        charcacterController.Move(finalMove * Time.deltaTime);
    }

    void HandleJumpAndGravity()
    {
        if (charcacterController.isGrounded)
        {
            // เล็ก ๆ น้อย ๆ เพื่อให้ติดพื้น
            if (verticalVelocity < 0f) verticalVelocity = -1f;

            if (Input.GetKeyDown(KeyCode.Space))
                verticalVelocity = jumpHeight;       // ใช้ความเร็วที่คำนวณไว้
        }

        // ใส่แรงโน้มถ่วงทุกเฟรม (world-space แล้ว ไม่ต้อง TransformDirection)
        verticalVelocity -= gravityValue * Time.deltaTime;
    }


    private void CalculateCameraMovement()
    {
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");

        Vector3 currentRotation = transform.localEulerAngles;
        currentRotation.y = currentRotation.y + mouseX * cameraSensitivity;
        transform.localRotation = Quaternion.AngleAxis(currentRotation.y, Vector3.up);


        Vector3 currentMainCameraRotaion = mainCamera.gameObject.transform.localEulerAngles;
        currentMainCameraRotaion.x = currentMainCameraRotaion.x - mouseY * cameraSensitivity;
        // Debug.Log(currentMainCameraRotaion.x);
        // float rotationCameraVal = NormalizeAngle(currentMainCameraRotaion.x);
        if (currentMainCameraRotaion.x <= 300f && currentMainCameraRotaion.x >= 21f) return;
        // currentMainCameraRotaion.x = Mathf.Clamp(currentMainCameraRotaion.x, 0f, 20f);
        mainCamera.gameObject.transform.localRotation = Quaternion.AngleAxis(currentMainCameraRotaion.x, Vector3.right);
        // aimObject.transform.localRotation = Quaternion.AngleAxis(currentMainCameraRotaion.x, Vector3.right);
    }
}
