using Godot;
using System;

public partial class MainMenu : Control
{
    [Export] public Button playButton;
    [Export] public Button settingsButton;
    [Export] public Button exitButton;
    [Export] public SettingsMenu settingsMenu;


    public override void _Ready()
    {
        GetTree().Paused = false;
        GameManager.Instance.currentState = GameManager.GameState.MainMenu;

        playButton.Pressed += OnPlayPressed;
        settingsButton.Pressed += OnSettingsPressed;
        exitButton.Pressed += OnExitPressed;

        playButton.GrabFocus(); // so enter works right away
    }

    private void OnPlayPressed()
    {
        GameManager.Instance.StartNewGame();
    }

    private void OnSettingsPressed()
    {
	    settingsMenu.Open();    
    }

    private void OnExitPressed()
    {
        GetTree().Quit();
    }
}
