using UnityEngine;

public class ForceController3D : MonoBehaviour
{
    public float forcePower = 500f;

    void Update()
    {
        // Nhấn Space để đẩy vật thể về phía trước
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Rigidbody rb = GetComponent<Rigidbody>();
            rb.AddForce(Vector3.forward * forcePower);
        }
    }
}
