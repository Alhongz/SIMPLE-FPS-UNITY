using UnityEngine;

public class MouseMovement : MonoBehaviour
{
    public float mouseSensitivity = 500f;

    float xRotation = 0f;
    float yRotation = 0f;
    public float topClamp = -90f;
    public float bottomClamp = 90f;

    // Update is called once per frame
    void Update()
    {
        if (AimLabManager.Instance != null && !AimLabManager.Instance.isGameActive)
        {
            return; 
        }
        //Dapetin input mouse
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        //Rotasi Mouse (Atas Bawah)
        xRotation -= mouseY;

        // Clamp the rotaion
        xRotation = Mathf.Clamp(xRotation, topClamp, bottomClamp);

        // Rotation around the y axis (Look left and right)
        yRotation += mouseX;

        // Apply rotaions to our transform
        transform.localRotation = Quaternion.Euler(xRotation, yRotation, 0f);
    }
}
