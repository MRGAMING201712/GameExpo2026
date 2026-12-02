using Godot;
using System;

public partial class CameraShake : Camera2D
{
    public static CameraShake Instance { get; private set; }

    [Export] public float maxOffset = 12f;
    [Export] public float decaySpeed = 4f;

    private float intensity = 0f;

    public override void _Ready()
    {
        Instance = this;
    }

    public override void _ExitTree()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void Shake(float strength)
    {
        intensity = Mathf.Min(intensity + strength, 1f);
    }

    public override void _Process(double delta)
    {
        if (intensity <= 0f)
        {
            Offset = Vector2.Zero;
            return;
        }

        intensity = Mathf.Max(intensity - decaySpeed * (float)delta, 0f);

        float amount = maxOffset * intensity * intensity;
        float x = (float)GD.RandRange(-amount, amount);
        float y = (float)GD.RandRange(-amount, amount);

        Offset = new Vector2(Mathf.Round(x), Mathf.Round(y));
    }
}