using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class HandheldMenu : MonoBehaviour
{
    [SerializeField] private GameObject menu;
    [SerializeField] private InputActionReference menuAction;

    private bool isMenuActive = false;

    private void OnEnable()
    {
        menuAction.action.Enable();
        menuAction.action.performed += OnMenuPressed;
    }

    private void OnDisable()
    {
        menuAction.action.performed -= OnMenuPressed;
        menuAction.action.Disable();
    }

    private void OnMenuPressed(InputAction.CallbackContext context)
    {
        ToggleMenu();
    }

    public void ToggleMenu()
    {
        isMenuActive = !isMenuActive;
        menu.SetActive(isMenuActive);
    }

    public void LoadMainMenu()
    {
        SceneManager.LoadScene(0);
    }
}