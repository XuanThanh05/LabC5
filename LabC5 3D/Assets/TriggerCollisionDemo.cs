using UnityEngine;

public class TriggerCollisionDemo : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "CollisionBox")
        {
            Debug.Log("Va chạm vật lý với CollisionBox");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "TriggerBox")
        {
            Debug.Log("Đi vào vùng TriggerBox");
        }
    }
}
