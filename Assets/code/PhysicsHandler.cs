using UnityEngine;

public class PhysicsHandler : MonoBehaviour
{
    // 1. Xử lý va chạm vật lý (Bị chặn lại)
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // In ra tên vật thể vừa chạm vào
        Debug.Log("COLLISION: Player đã đâm sầm vào " + collision.gameObject.name);
    }

    // 2. Xử lý khi đi vào vùng Trigger (Xuyên qua)
    private void OnTriggerEnter2D(Collider2D other)
    {
        // In ra tên vùng vừa đi xuyên qua
        Debug.Log("TRIGGER: Player đã đi xuyên qua vùng " + other.gameObject.name);
    }
}