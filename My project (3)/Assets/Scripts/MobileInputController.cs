using UnityEngine;
using UnityEngine.EventSystems;

public class MobileInputController : MonoBehaviour
{
    [Header("Touch Controls")]
    public bool enableTouchControls = true;
    public float joystickRadius = 80f;
    public float runThreshold = 0.85f;
    public float tapMaxDuration = 0.25f;
    public float tapMaxMovement = 20f;

    private Vector2 movement;
    private bool isRunning;

    private int movementFingerId = -1;
    private Vector2 movementStart;
    private Vector2 movementCurrent;

    private int actionFingerId = -1;
    private Vector2 actionStart;
    private float actionStartTime;

    private bool attackPressed;
    private bool minePressed;
    private bool chopPressed;
    private bool interactPressed;
    private bool hability01Pressed;

    public Vector2 Movement => movement;
    public bool IsRunning => isRunning;
    public bool HasMovementInput => movementFingerId != -1 || movement.sqrMagnitude > 0.001f;

    void Update()
    {
        if (!enableTouchControls || !Input.touchSupported)
        {
            movement = Vector2.zero;
            isRunning = false;
            return;
        }

        UpdateTouchControls();
    }

    public void SetMovement(Vector2 value)
    {
        movement = Vector2.ClampMagnitude(value, 1f);
        isRunning = movement.magnitude >= runThreshold;
    }

    public void SetRunning(bool running)
    {
        isRunning = running;
    }

    public void PressAttack()
    {
        attackPressed = true;
    }

    public void PressMine()
    {
        minePressed = true;
    }

    public void PressChop()
    {
        chopPressed = true;
    }

    public void PressInteract()
    {
        interactPressed = true;
    }

    public void PressHability01()
    {
        hability01Pressed = true;
    }

    public bool ConsumeAttack()
    {
        return Consume(ref attackPressed);
    }

    public bool ConsumeMine()
    {
        return Consume(ref minePressed);
    }

    public bool ConsumeChop()
    {
        return Consume(ref chopPressed);
    }

    public bool ConsumeInteract()
    {
        return Consume(ref interactPressed);
    }

    public bool ConsumeHability01()
    {
        return Consume(ref hability01Pressed);
    }

    void UpdateTouchControls()
    {
        if (Input.touchCount == 0)
        {
            ResetTouchState();
            return;
        }

        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);
            if (IsTouchOverUI(touch))
            {
                continue;
            }

            bool isLeftSide = touch.position.x <= Screen.width * 0.5f;

            if (touch.phase == TouchPhase.Began)
            {
                if (isLeftSide && movementFingerId == -1)
                {
                    movementFingerId = touch.fingerId;
                    movementStart = touch.position;
                    movementCurrent = touch.position;
                }
                else if (!isLeftSide && actionFingerId == -1)
                {
                    actionFingerId = touch.fingerId;
                    actionStart = touch.position;
                    actionStartTime = Time.time;
                }
            }

            if (touch.fingerId == movementFingerId)
            {
                if (touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary)
                {
                    movementCurrent = touch.position;
                }
                else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                {
                    movementFingerId = -1;
                    movement = Vector2.zero;
                    isRunning = false;
                }
            }

            if (touch.fingerId == actionFingerId)
            {
                if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                {
                    HandleActionTouch(touch.position);
                    actionFingerId = -1;
                }
            }
        }

        UpdateMovementFromTouch();
    }

    void HandleActionTouch(Vector2 endPosition)
    {
        float duration = Time.time - actionStartTime;
        float distance = Vector2.Distance(actionStart, endPosition);

        if (duration <= tapMaxDuration && distance <= tapMaxMovement)
        {
            attackPressed = true;
        }
    }

    void UpdateMovementFromTouch()
    {
        if (movementFingerId == -1)
        {
            movement = Vector2.zero;
            isRunning = false;
            return;
        }

        Vector2 delta = movementCurrent - movementStart;
        movement = Vector2.ClampMagnitude(delta / joystickRadius, 1f);
        isRunning = movement.magnitude >= runThreshold;
    }

    void ResetTouchState()
    {
        movementFingerId = -1;
        actionFingerId = -1;
        movement = Vector2.zero;
        isRunning = false;
    }

    bool IsTouchOverUI(Touch touch)
    {
        if (EventSystem.current == null)
        {
            return false;
        }

        return EventSystem.current.IsPointerOverGameObject(touch.fingerId);
    }

    bool Consume(ref bool flag)
    {
        if (!flag)
        {
            return false;
        }

        flag = false;
        return true;
    }
}
