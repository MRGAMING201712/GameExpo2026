using Godot;
using System;

public partial class GameOver : Node2D
{
    [Export] public Button retryButton;
    [Export] public Button mainMenuButton;
    [Export] public Label zonesLabel; // shows zones cleared
    [Export] public Label timeLabel;  // shows time taken to complete the run

    public override void _Ready()
    {
        GameManager gm = GameManager.Instance;
        int totalZones = gm.levelScenes.Length + 1;

        if (zonesLabel != null)
        {
            zonesLabel.Text = "ZONES CLEARED: " + gm.zonesCleared + " / " + totalZones;
        }
        if (timeLabel != null)
        {
            timeLabel.Text = "TIME: " + GameManager.FormatTime(gm.runTime);
        }

        retryButton.Pressed += OnRetryPressed;
        mainMenuButton.Pressed += OnMainMenuPressed;

        retryButton.GrabFocus();
    }

    private void OnRetryPressed()
    {    GD.Print("Retry pressed");
        GameManager.Instance.StartNewGame();
    }

    private void OnMainMenuPressed()
    {    GD.Print("Main menu pressed");

        GameManager.Instance.GoToMainMenu();
    }
}
