using UnityEngine;

public class CharacterMovement : MonoBehaviour
{
    public float speed = 5f;       // Tốc độ di chuyển
    public float rotateSpeed = 3f; // Tốc độ xoay chuột

    private CharacterController controller;

    void Start()
    {
        // Lấy component CharacterController
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        // 1. Xoay nhân vật theo chuột (Trái/Phải)
        float mouseX = Input.GetAxis("Mouse X");
        transform.Rotate(0, mouseX * rotateSpeed, 0);

        // 2. Di chuyển tới/lùi và trái/phải
        float horizontal = Input.GetAxis("Horizontal"); // Phím A/D
        float vertical = Input.GetAxis("Vertical");     // Phím W/S

        // Tạo vector hướng di chuyển theo hướng mặt của nhân vật
        Vector3 move = transform.right * horizontal + transform.forward * vertical;

        // 3. Thực hiện di chuyển
        // SimpleMove tự động tính toán trọng lực để nhân vật bám dính mặt đất
        controller.SimpleMove(move * speed);
    }
}