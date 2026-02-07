using UnityEngine;

public class CharacterControllerMove : MonoBehaviour
{
    public float speed = 5f;
    public float gravity = 9.8f;

    private CharacterController controller;
    private Vector3 velocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 move = transform.right * h + transform.forward * v;
        controller.SimpleMove(move * speed);
    }

}
