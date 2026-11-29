using Godot;
using System;

public partial class MainMenu : Node2D
{
    [Export] public Button playButton;
    [Export] public Button settingsButton;

    public override void _Ready()
    {
        GetTree().Paused = false;
        GameManager.Instance.currentState = GameManager.GameState.MainMenu;

        playButton.Pressed += OnPlayPressed;
        settingsButton.Pressed += OnSettingsPressed;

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
}
