using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

public class MobileJoystick : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerMoveHandler
{
    [SerializeField]
    private RectTransform m_Joystick;
    [SerializeField]
    private RectTransform m_Thumb;
    [SerializeField]
    private float m_MaxDistance = 50f;
    
    private Vector2 m_StartPosition;
    private Gamepad m_VirtualGamepad;
    
    private bool m_Active = false;
    public bool Active
    {
        get => m_Active;
        set
        {
            m_Active = value;
            m_Joystick.gameObject.SetActive(m_Active);
        }
    }

    private void OnEnable()
    {
        m_Joystick.gameObject.SetActive(false);
        m_VirtualGamepad = InputSystem.AddDevice<Gamepad>();
        m_VirtualGamepad.MakeCurrent();
    }

    private void OnDisable()
    {
        InputState.Change(m_VirtualGamepad.leftStick, Vector2.zero);
        InputSystem.RemoveDevice(m_VirtualGamepad);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        Active = true;
        m_StartPosition = eventData.position;
        m_Joystick.position = m_StartPosition;
        m_Thumb.position = m_StartPosition;
    }
    
    public void OnPointerUp(PointerEventData eventData)
    {
        Active = false;
        InputState.Change(m_VirtualGamepad.leftStick, Vector2.zero);
    }
    
    public void OnPointerMove(PointerEventData eventData)
    {
        if (!Active)
        {
            return;
        }
        Vector2 thumbPosition = eventData.position;
        Vector2 distance = (thumbPosition - m_StartPosition);
        distance = Vector2.ClampMagnitude(distance, m_MaxDistance);
        Vector2 distanceNormalized = Vector2.ClampMagnitude(distance / m_MaxDistance, 1f);
        m_Thumb.position = m_StartPosition + distance;
        InputState.Change(m_VirtualGamepad.leftStick, distanceNormalized);
    }
}
