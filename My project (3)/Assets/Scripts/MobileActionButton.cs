using UnityEngine;
using UnityEngine.EventSystems;

public class MobileActionButton : MonoBehaviour, IPointerDownHandler
{
    public enum ActionType
    {
        Attack,
        Mine,
        Chop,
        Interact,
        Hability01
    }

    [SerializeField] private ActionType action;
    [SerializeField] private MobileInputController inputController;

    void Awake()
    {
        if (inputController == null)
        {
            inputController = FindFirstObjectByType<MobileInputController>();
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (inputController == null)
        {
            return;
        }

        switch (action)
        {
            case ActionType.Attack:
                inputController.PressAttack();
                break;
            case ActionType.Mine:
                inputController.PressMine();
                break;
            case ActionType.Chop:
                inputController.PressChop();
                break;
            case ActionType.Interact:
                inputController.PressInteract();
                break;
            case ActionType.Hability01:
                inputController.PressHability01();
                break;
        }
    }
}
