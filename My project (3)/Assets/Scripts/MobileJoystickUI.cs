using UnityEngine;
using UnityEngine.EventSystems;

public class MobileJoystickUI : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [Header("References")]
    [SerializeField] private RectTransform joystickBackground;
    [SerializeField] private RectTransform joystickHandle;
    [SerializeField] private MobileInputController inputController;

    [Header("Settings")]
    [SerializeField] private float maxRadius = 80f;

    private Vector2 startPosition;

    void Awake()
    {
        if (inputController == null)
        {
            inputController = FindFirstObjectByType<MobileInputController>();
        }

        if (joystickBackground != null)
        {
            startPosition = joystickBackground.anchoredPosition;
        }
        else if (joystickHandle != null)
        {
            startPosition = joystickHandle.anchoredPosition;
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        UpdateJoystick(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        UpdateJoystick(eventData);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        ResetJoystick();
    }

    void UpdateJoystick(PointerEventData eventData)
    {
        if (joystickBackground == null)
        {
            return;
        }

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            joystickBackground,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 localPoint);

        Vector2 clamped = Vector2.ClampMagnitude(localPoint, maxRadius);
        Vector2 normalized = clamped / maxRadius;

        if (joystickHandle != null)
        {
            joystickHandle.anchoredPosition = clamped;
        }

        if (inputController != null)
        {
            inputController.SetMovement(normalized);
        }
    }

    void ResetJoystick()
    {
        if (joystickHandle != null)
        {
            joystickHandle.anchoredPosition = Vector2.zero;
        }

        if (inputController != null)
        {
            inputController.SetMovement(Vector2.zero);
        }
    }
}
