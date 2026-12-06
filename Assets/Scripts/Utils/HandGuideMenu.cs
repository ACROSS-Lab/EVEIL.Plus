using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class HandGuideMenu : MonoBehaviour
{
    [Header("UI Elements")]
    [Tooltip("The Canvas or Panel GameObject to toggle on and off.")]
    [SerializeField] private GameObject menuCanvas;

    [Header("Inputs")]
    [Tooltip("Reference to the Input Action assigned to the controller button.")]
    [SerializeField] private InputActionReference AButton;
    [SerializeField] private InputActionReference BButton;

    public UnityEvent GuideToggled;
    public UnityEvent GuideOpened;
    public UnityEvent GuideClosed;

    bool isActivated = true;
    
    private void Update()
    {
        if (!isActivated) return;
        ToggleMenuInput();
    }

    private void ToggleMenuInput()
    {
        // Check if the button mapped to the InputActionReference was pressed this frame
        if (AButton != null && AButton.action.WasPerformedThisFrame() || BButton != null && BButton.action.WasPerformedThisFrame())
        {
            ToggleMenu();
        }
    }

    public void ToggleMenu()
    {
        if (menuCanvas != null)
        {
            bool isOpening = !menuCanvas.activeSelf;
            
            // Toggle the active state of the canvas
            menuCanvas.SetActive(!menuCanvas.activeInHierarchy);
            GuideToggled.Invoke();
            
            if (isOpening)
            {
                GuideOpened?.Invoke();
            }
            else
            {
                GuideClosed?.Invoke();
            }
        }
    }

    public void ToggleClose()
    {
        if (menuCanvas != null && menuCanvas.activeSelf)
        {
            menuCanvas.SetActive(false);
            GuideToggled.Invoke();
            GuideClosed?.Invoke();
        }

        isActivated = false;
    }

    public void ToggleOpen()
    {
        isActivated = true;
    }
}