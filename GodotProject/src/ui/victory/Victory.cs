using Godot;
using System;

public partial class Victory : Node2D
{    
    [Export] public Button playAgainButton;
    [Export] public Button mainMenuButton;
    [Export] public Label zonesLabel;
    [Export] public Label timeLabel;

    public override void _Ready()
    {
        GameManager gm = GameManager.Instance;
        int totalZones = gm.levelScenes.Length + 1; // +1 for the boss zone

        if (zonesLabel != null)
        {
            zonesLabel.Text = "ZONES CLEARED: " + gm.zonesCleared + " / " + totalZones;
        }
        if (timeLabel != null)
        {
            timeLabel.Text = "TIME: " + GameManager.FormatTime(gm.runTime);
        }

        playAgainButton.Pressed += OnPlayAgainPressed;
        mainMenuButton.Pressed += OnMainMenuPressed;

        playAgainButton.GrabFocus();
    }

    private void OnPlayAgainPressed()
    {
        GameManager.Instance.StartNewGame();
    }

    private void OnMainMenuPressed()
    {
        GameManager.Instance.GoToMainMenu();
    }
}
