using UnityEngine;
using UnityEngine.InputSystem;

public class CursorVisibility : MonoBehaviour
{

    private void OnEnable()
    {
        UserInput.OnMouseMovedAction += ShowCursor;
    }

    private void OnDisable()
    {
        UserInput.OnMouseMovedAction -= ShowCursor;
    }


    private void Update()
    {
       if (MenuController.instance.IsMenuOpen)
       {
            if (UserInput.MoveInput != Vector2.zero)
            {
                HideCursor();
            }
       }

    }


    private void HideCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void ShowCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
