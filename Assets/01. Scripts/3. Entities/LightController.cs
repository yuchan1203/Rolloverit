using UnityEngine;

public class LightController : MonoBehaviour
{
    [SerializeField] private float lightRotationX = 90f;

    // 에디터에서 값을 수정할 때 즉시 실행되어 Transform에 반영합니다.
    private void OnValidate()
    {
        Vector3 currentRotation = transform.localEulerAngles;
        currentRotation.x = lightRotationX;
        transform.localEulerAngles = currentRotation;
    }
}