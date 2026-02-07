using UnityEngine;

public class ForceTest3D : MonoBehaviour
{
    public float jumpForce = 5f; // Lực nhảy
    private Rigidbody rb;

    void Start()
    {
        // Lấy component Rigidbody gắn trên vật thể này
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Khi nhấn phím Cách (Space)
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // Thêm một lực hướng lên trên (Vector3.up) theo kiểu Impulse (lực tức thời)
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

            // Hoặc đẩy tới trước:
            // rb.AddForce(Vector3.forward * jumpForce, ForceMode.Impulse);

            Debug.Log("Đã va chạm!");
        }
    }
}