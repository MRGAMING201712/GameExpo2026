using Godot;

public partial class MenuEffects : Node
{
    [ExportGroup("Splats")]
    [Export] public Control splatLayer;
    [Export] public Texture2D[] splatTextures;
    [Export] public float spawnInterval = 0.35f;
    [Export] public float splatLifetime = 4f;
    [Export] public float minSplatSize = 70f;
    [Export] public float maxSplatSize = 150f;
    [Export] public float splatOpacity = 0.75f;
    [Export] public float keepClearBottom = 80f; // don't spawn over the controls text at the bottom

    [ExportGroup("Background")]
    [Export] public Control background;
    [Export] public float zoomAmount = 0.03f;
    [Export] public float zoomSpeed = 0.25f;

    [ExportGroup("Title")]
    [Export] public Control title;
    [Export] public float bobHeight = 4f;
    [Export] public float bobSpeed = 2f;

    private Color[] splatColors =
    {
        new Color(0.89f, 0.23f, 0.27f), // red
        new Color(0.23f, 0.37f, 0.82f), // blue
        new Color(1f, 0.82f, 0.25f), // yellow
    };

    private float time = 0f;
    private float spawnTimer = 0f;
    private float titleStartY;

    public override void _Ready()
    {
        if (title != null)
        {
            titleStartY = title.Position.Y;
        }

        if (background != null)
        {
            background.TextureFilter = CanvasItem.TextureFilterEnum.Linear;
        }

        // start with a few splats already on screen
        for (int i = 0; i < 8; i++)
        {
            SpawnSplat();
        }
    }

    public override void _Process(double delta)
    {
        time += (float)delta;

        spawnTimer -= (float)delta;
        if (spawnTimer <= 0f)
        {
            spawnTimer = spawnInterval;
            SpawnSplat();
        }

        if (background != null)
        {
            float zoom = 1f + zoomAmount + Mathf.Sin(time * zoomSpeed) * zoomAmount;
            background.PivotOffset = background.Size / 2f;
            background.Scale = new Vector2(zoom, zoom);
        }

        if (title != null)
        {
            float offset = Mathf.Round(Mathf.Sin(time * bobSpeed) * bobHeight);
            title.Position = new Vector2(title.Position.X, titleStartY + offset);
        }
    }

    private void SpawnSplat()
    {
        if (splatLayer == null || splatTextures == null || splatTextures.Length == 0)
        {
            return;
        }

        float size = (float)GD.RandRange(minSplatSize, maxSplatSize);
        Vector2 screen = splatLayer.Size;

        TextureRect splat = new TextureRect();
        splat.Texture = splatTextures[GD.RandRange(0, splatTextures.Length - 1)];
        splat.ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize;
        splat.StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered;
        splat.MouseFilter = Control.MouseFilterEnum.Ignore;
        splat.Size = new Vector2(size, size);
        splat.PivotOffset = new Vector2(size / 2f, size / 2f);
        splat.Position = new Vector2
        ((float)GD.RandRange(-size / 2f, screen.X - size / 2f), (float)GD.RandRange(-size / 2f, screen.Y - keepClearBottom - size));
        splat.Rotation = (float)GD.RandRange(0, Mathf.Tau);

        Color color = splatColors[GD.RandRange(0, splatColors.Length - 1)];
        color.A = 0f; // starts invisible, fades in below
        splat.Modulate = color;
        splat.Scale = new Vector2(0.2f, 0.2f);
        splatLayer.AddChild(splat);

        // pop in, wait, fade out, then delete
        Tween tween = splat.CreateTween();
        tween.SetParallel(true);
        tween.TweenProperty(splat, "scale", Vector2.One, 0.25f).SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
        tween.TweenProperty(splat, "modulate:a", splatOpacity, 0.15f);
        tween.SetParallel(false);
        tween.TweenInterval(splatLifetime);
        tween.TweenProperty(splat, "modulate:a", 0f, 1f);
        tween.TweenCallback(Callable.From(splat.QueueFree));
    }
}
