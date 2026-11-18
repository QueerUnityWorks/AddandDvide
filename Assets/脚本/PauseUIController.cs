using UnityEngine;

public class PauseUIController : MonoBehaviour
{
    public UIConmonController pausePanel;

    private void Awake()
    {
        if (pausePanel != null) pausePanel.CloseCanvas();
    }

    private void OnEnable()
    {
        EventBus.OnPauseChanged += HandlePause;
    }

    private void OnDisable()
    {
        EventBus.OnPauseChanged -= HandlePause;
    }

    private void HandlePause(bool paused)
    {
        if (pausePanel != null) pausePanel.SetCanvasActive(paused);
    }
}
