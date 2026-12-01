using Godot;
using System;

public partial class MainMenu : Control
{
    [Export] public Button playButton;
    [Export] public Button settingsButton;
    [Export] public Button exitButton;

    public override void _Ready()
    {
        GetTree().Paused = false;
        GameManager.Instance.currentState = GameManager.GameState.MainMenu;

        playButton.Pressed += OnPlayPressed;
        settingsButton.Pressed += OnSettingsPressed;
        exitButton.Pressed += OnExitPressed;

        playButton.GrabFocus(); // so Enter works right away
    }

    private void OnPlayPressed()
    {
        GameManager.Instance.StartNewGame();
    }

    private void OnSettingsPressed()
    {
        // wip maybe
    }

    private void OnExitPressed()
    {
        GetTree().Quit();
    }
}
