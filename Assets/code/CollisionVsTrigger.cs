using UnityEngine;

public class CollisionVsTrigger : MonoBehaviour
{
    // 1. Xử lý va chạm CỨNG (Collision)
    // Lưu ý tham số là "Collision" (chứa thông tin lực, điểm va chạm...)
    private void OnCollisionEnter(Collision collision)
    {
        // Đổi màu sang Đỏ khi đâm vào tường
        GetComponent<Renderer>().material.color = Color.red;

        Debug.Log("COLLISION: Đã đâm sầm vào vật cứng: " + collision.gameObject.name);
    }

    // 2. Xử lý va chạm MỀM (Trigger)
    // Lưu ý tham số là "Collider" (chỉ là cái vỏ va chạm)
    private void OnTriggerEnter(Collider other)
    {
        // Đổi màu sang Xanh khi đi vào vùng trigger
        GetComponent<Renderer>().material.color = Color.green;

        Debug.Log("TRIGGER: Đã đi xuyên qua vùng: " + other.gameObject.name);
    }

    // Hàm reset màu khi thoát khỏi va chạm (để dễ nhìn)
    private void OnCollisionExit(Collision collision)
    {
        GetComponent<Renderer>().material.color = Color.white;
    }
}