using UnityEngine;

public class Mouse_Behaviour : MonoBehaviour
{
    public Transform playerBody;

    float xRotation = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * 600 * Time.deltaTime; //GetAxis values are usually very small, typically in the range is -1 to 1. This is why we only have 10f as max values in the next lines.
        float mouseY = Input.GetAxis("Mouse Y") * 600 * Time.deltaTime; //GetAxis values are usually very small, typically in the range is -1 to 1. This is why we only have 10f as max values in the next lines.
        mouseX = Mathf.Clamp(mouseX, -10f, 10f);
        mouseY = Mathf.Clamp(mouseY, -10f, 10f);
        // Vertical rotation (up/down)
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // Horizontal rotation (left/right)
        playerBody.Rotate(Vector3.up * mouseX);
    }
}