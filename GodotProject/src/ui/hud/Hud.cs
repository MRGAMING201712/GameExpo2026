using Godot;
using System;

public partial class Hud : Control
{    
    [Export] public HBoxContainer heartsContainer;
    [Export] public Texture2D fullHeart;
    [Export] public Texture2D halfHeart;
    [Export] public Texture2D emptyHeart;

    [Export] public Control coverageBar;
    [Export] public ColorRect redFill;
    [Export] public ColorRect blueFill;
    [Export] public ColorRect yellowFill;
    [Export] public ColorRect goalMarker;
    [Export] public Label coverageLabel;
    [Export] public Label zoneLabel;
    [Export] public Label timerLabel;
    [Export] public Label colorLabel;
    [Export] public Label messageLabel;
    [Export] public float messageTime = 2.5f;

    private float messageTimer = 0f;
    private string[] colorNames = { "RED", "BLUE", "YELLOW" };

    public override void _Ready()
    {
        if (messageLabel != null)
        {
            messageLabel.Visible = false;
        }

        if (redFill != null)
        {
            redFill.Color = PaintManager.Instance.palette[(int)PaintColor.Red];
        }
        if (blueFill != null)
        {
            blueFill.Color = PaintManager.Instance.palette[(int)PaintColor.Blue];
        }
        if (yellowFill != null)
        {
            yellowFill.Color = PaintManager.Instance.palette[(int)PaintColor.Yellow];
        }
        EventManager.Instance.PlayerHealthChanged += OnHealthChanged;
        EventManager.Instance.CoverageChanged += OnCoverageChanged;
        EventManager.Instance.PaintColorChanged += OnColorChanged;
        EventManager.Instance.ZoneStarted += OnZoneStarted;
        EventManager.Instance.GateOpened += OnGateOpened;
        EventManager.Instance.GameWon += OnGameWon;
    }

    public override void _ExitTree()
    {
        EventManager.Instance.PlayerHealthChanged -= OnHealthChanged;
        EventManager.Instance.CoverageChanged -= OnCoverageChanged;
        EventManager.Instance.PaintColorChanged -= OnColorChanged;
        EventManager.Instance.ZoneStarted -= OnZoneStarted;
        EventManager.Instance.GateOpened -= OnGateOpened;
        EventManager.Instance.GameWon -= OnGameWon;
    }

    public override void _Process(double delta)
    {
        if (timerLabel != null)
        {
            timerLabel.Text = GameManager.FormatTime(GameManager.Instance.runTime);
        }
        
        UpdateCoverageBar();
        
        if (messageTimer > 0f)
        {
            messageTimer -= (float)delta;
            if (messageTimer <= 0f && messageLabel != null)
            {
                messageLabel.Visible = false;
            }
        }
    }

    private void OnHealthChanged(int current, int max)
    {
        if (heartsContainer == null)
        {
            return;
        }

        // each heart is worth 2 health: 2 = full, 1 = half, 0 = empty
        for (int i = 0; i < heartsContainer.GetChildCount(); i++)
        {
            TextureRect heart = heartsContainer.GetChild(i) as TextureRect;
            if (heart == null)
            {
                continue;
            }
            heart.Visible = i * 2 < max;
            int healthInThisHeart = current - i * 2;
            if (healthInThisHeart >= 2)
            {
                heart.Texture = fullHeart;
            }
            else if (healthInThisHeart == 1)
            {
                heart.Texture = halfHeart;
            }
            else
            {
                heart.Texture = emptyHeart;
            }
        }
    }

    private void OnCoverageChanged(float coverage)
    {
        int percent = Mathf.RoundToInt(coverage * 100);
        int goalPercent = Mathf.RoundToInt(GameManager.Instance.coverageToWin * 100);

        if (coverageLabel != null)
        {
            if (percent >= goalPercent)
            {
                coverageLabel.Text = "PAINTED " + percent + "% - GOAL MET!";
            }
            else
            {
                coverageLabel.Text = "PAINTED " + percent + "% / " + goalPercent + "%";
            }
        }
    }

    private void OnColorChanged(int colorIndex, int maxColor)
    {
        if (colorLabel == null)
        {
            return;
        }
        colorLabel.Text = "COLOR: " + colorNames[colorIndex];
        colorLabel.AddThemeColorOverride("font_color", PaintManager.Instance.palette[colorIndex + 1]);
    }

    private void UpdateCoverageBar()
    {
        if (coverageBar == null)
        {
            return;
        }

        float barWidth = coverageBar.Size.X;
        float barHeight = coverageBar.Size.Y;
        float x = 0f; // where the next color starts

        x = PlaceFill(redFill, PaintColor.Red, x, barWidth, barHeight);
        x = PlaceFill(blueFill, PaintColor.Blue, x, barWidth, barHeight);
        x = PlaceFill(yellowFill, PaintColor.Yellow, x, barWidth, barHeight);

        if (goalMarker != null)
        {
            float goalX = barWidth * GameManager.Instance.coverageToWin;
            goalMarker.Position = new Vector2(goalX - goalMarker.Size.X / 2f, 0f);
            goalMarker.Size = new Vector2(goalMarker.Size.X, barHeight);
        }
    }

    private float PlaceFill(ColorRect fill, PaintColor color, float x, float barWidth, float barHeight)
    {
        float width = barWidth * PaintManager.Instance.GetColorCoverage(color);
        if (fill != null)
        {
            fill.Position = new Vector2(x, 0f);
            fill.Size = new Vector2(width, barHeight);
        }
        return x + width;
    }

    private void OnZoneStarted(int zoneIndex)
    {
        Player player = MainGame.Instance.player;
        OnHealthChanged(player.health.currentHealth, player.health.GetMaxHealth());

        string zoneName;
        string message;
        if (GameManager.Instance.bIsBossZone)
        {
            zoneName = "FINAL ZONE";
            message = "FINAL ZONE\nPAINT THE WHOLE TOWN!";
        }
        else if (zoneIndex == 1)
        {
            zoneName = "ZONE 2";
            message = "ZONE 2\nNEW COLOR: BLUE!";
        }
        else if (zoneIndex == 2)
        {
            zoneName = "ZONE 3";
            message = "ZONE 3\nNEW COLOR: YELLOW!";
        }
        else
        {
            zoneName = "ZONE " + (zoneIndex + 1);
            message = zoneName;
        }

        if (zoneLabel != null)
        {
            zoneLabel.Text = zoneName;
        }
        ShowMessage(message);
    }

    private void OnGateOpened()
    {
        ShowMessage("GATE OPEN!\nHEAD TO THE EXIT");
    }

    private void OnGameWon()
    {
        ShowMessage("TOWN RESTORED!");
    }

    private void ShowMessage(string text)
    {
        if (messageLabel == null)
        {
            return;
        }
        messageLabel.Text = text;
        messageLabel.Visible = true;
        messageTimer = messageTime;
    }
}
