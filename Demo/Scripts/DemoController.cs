using UnityEngine;
using UnityEngine.InputSystem;

public class DemoController : MonoBehaviour
{
    InputAction m_Action;
    
    void Start()
    {
        m_Action = new InputAction();
        m_Action.AddBinding("<Gamepad>/leftStick");
        m_Action.Enable();
    }

    void Update()
    {
        Debug.Log($"{m_Action.ReadValue<Vector2>()}");
    }
}
