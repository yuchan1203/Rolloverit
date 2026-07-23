using UnityEngine;

public class Item : MonoBehaviour
{
    private const float itemRotationX = 0f;
    private const float itemScaleX = 0.3f;
    private const float itemScaleY = 0.3f;
    private const float itemScaleZ = 0.3f;
    private const float rotateSpeed = 90f;

    private void OnValidate()
    {
        Vector3 currentRotation = transform.localEulerAngles;
        currentRotation.x = itemRotationX;
        transform.localEulerAngles = currentRotation;

        Vector3 currentScale = transform.localScale;
        currentScale.x = itemScaleX;
        currentScale.y = itemScaleY;
        currentScale.z = itemScaleZ;
        transform.localScale = currentScale;
    }

    void Update()
    {
        transform.Rotate(Vector3.up * rotateSpeed * Time.deltaTime, Space.World);
    }

}