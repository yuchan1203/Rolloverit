using UnityEngine;
using UnityEngine.EventSystems;

// 화면 드래그로 이동 입력을 만드는 가상 조이스틱. Input System 액션을 거치지 않고
// PlayerBall.SetMoveInput()을 직접 호출하므로 .inputactions 자산 수정이 필요 없음.
// background(고정 배경 이미지) 오브젝트에 이 스크립트를 붙이고, 그 자식으로 handle(손잡이 이미지)을 둘 것.
public class MobileJoystick : MonoBehaviour, IDragHandler, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private RectTransform background;
    [SerializeField] private RectTransform handle;
    [SerializeField] private float handleRange = 100f;
    [SerializeField] private PlayerBall targetPlayer; // 비워두면 "Player" 태그로 자동 탐색

    private Vector2 inputVector = Vector2.zero;

    void Start()
    {
        if (targetPlayer == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) targetPlayer = playerObj.GetComponent<PlayerBall>();
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (background == null) return;

        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            background, eventData.position, eventData.pressEventCamera, out localPoint);

        Vector2 clamped = Vector2.ClampMagnitude(localPoint, handleRange);
        if (handle != null) handle.anchoredPosition = clamped;

        inputVector = clamped / handleRange;
        ApplyMoveInput();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        inputVector = Vector2.zero;
        if (handle != null) handle.anchoredPosition = Vector2.zero;
        ApplyMoveInput();
    }

    private void ApplyMoveInput()
    {
        if (targetPlayer == null) return;
        targetPlayer.SetMoveInput(new Vector3(inputVector.x, 0, inputVector.y));
    }
}
