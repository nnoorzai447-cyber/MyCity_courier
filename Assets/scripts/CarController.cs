
using UnityEngine;

public class CarController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float turnSpeed = 180f;

    public float minX = -10f;
    public float maxX = 10f;
    public float minY = -10f;
    public float maxY = 10f;

    void Update()
    {
        float moveInput = Input.GetAxis("Vertical");
        float turnInput = Input.GetAxis("Horizontal");

        // Move the car
        transform.Translate(
            Vector3.up * moveInput * moveSpeed * Time.deltaTime
        );

        // Turn the car
        transform.Rotate(
            Vector3.forward * -turnInput * turnSpeed * Time.deltaTime
        );

        // Limit car position
        Vector3 position = transform.position;

        position.x = Mathf.Clamp(position.x, minX, maxX);
        position.y = Mathf.Clamp(position.y, minY, maxY);

        transform.position = position;
    }
}
