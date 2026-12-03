using Godot;
using System;

[GlobalClass]
public partial class SettingsMenu : Control
{
    [Export] public Button easyButton;
    [Export] public Button normalButton;
    [Export] public Button hardButton;
    [Export] public Button backButton;
    [Export] public Label difficultyLabel;
    [Export] public Label descriptionLabel;

    public override void _Ready()
    {
        Visible = false;

        easyButton.Pressed += OnEasyPressed;
        normalButton.Pressed += OnNormalPressed;
        hardButton.Pressed += OnHardPressed;
        backButton.Pressed += Close;

        UpdateLabel();
    }

    public void Close()
    {
        Visible = false;
    }

    public void Open()
    {
        Visible = true;
        UpdateLabel();
        backButton.GrabFocus();
    }

    private void OnEasyPressed()
    {
        GameManager.Instance.difficulty = GameManager.Difficulty.Easy;
        UpdateLabel();
    }

    private void OnNormalPressed()
    {
        GameManager.Instance.difficulty = GameManager.Difficulty.Normal;
        UpdateLabel();
    }

    private void OnHardPressed()
    {
        GameManager.Instance.difficulty = GameManager.Difficulty.Hard;
        UpdateLabel();
    }

    private void UpdateLabel()
    {
        GameManager.Difficulty current = GameManager.Instance.difficulty;

        if (difficultyLabel != null)
        {
            difficultyLabel.Text = "DIFFICULTY: " + current.ToString().ToUpper();
        }

        easyButton.Modulate = GetButtonTint(current == GameManager.Difficulty.Easy);
        normalButton.Modulate = GetButtonTint(current == GameManager.Difficulty.Normal);
        hardButton.Modulate = GetButtonTint(current == GameManager.Difficulty.Hard);

        if (descriptionLabel != null)
        {
            if (current == GameManager.Difficulty.Easy)
            {
                descriptionLabel.Text = "4 HEARTS  ·  BIGGER BRUSH  ·  FEWER ENEMIES";
            }
            else if (current == GameManager.Difficulty.Hard)
            {
                descriptionLabel.Text = "3 HEARTS  ·  FASTER SPAWNS  ·  MORE ENEMIES";
            }
            else
            {
                descriptionLabel.Text = "3 HEARTS  ·  NORMAL ENEMY SPAWNS";
            }
        }
    }

    private Color GetButtonTint(bool selected)
    {
        if (selected)
        {
            return Colors.White;
        }
        return new Color(1f, 1f, 1f, 0.5f);
    }
}
