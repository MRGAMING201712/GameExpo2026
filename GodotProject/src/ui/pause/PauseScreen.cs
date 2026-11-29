using Godot;
using System;

public partial class PauseScreen : Node2D
{
    [Export] public Button resumeButton;
    [Export] public Button restartButton;
    [Export] public Button mainMenuButton;

    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;
        Visible = false;

        resumeButton.Pressed += Resume;
        restartButton.Pressed += OnRestartPressed;
        mainMenuButton.Pressed += OnMainMenuPressed;
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (!@event.IsActionPressed("pause"))
        {
            return;
        }

        if (Visible)
        {
            Resume();
        }
        else if (GameManager.Instance.bCanControlPlayer)
        {
            Pause();
        }
    }

    private void Pause()
    {
        GetTree().Paused = true;
        Visible = true;
        resumeButton.GrabFocus();
    }

    private void Resume()
    {
        Visible = false;
        GetTree().Paused = false;
    }

    private void OnRestartPressed()
    {
        GameManager.Instance.StartNewGame();
    }

    private void OnMainMenuPressed()
    {
        GameManager.Instance.GoToMainMenu();
    }
}
