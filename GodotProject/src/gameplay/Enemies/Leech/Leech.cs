using Godot;
using System;

public partial class Leech : Enemy
{
	[Export] public float soakRadius = 10f;
	[Export] public float slamSoakRadius = 30f;
	[Export] public float maxSpeedMultiplier = 0.6f;
	[Export] public AnimatedSprite2D smallSprite;
	[Export] public AnimatedSprite2D mediumSprite;
	[Export] public AnimatedSprite2D largeSprite;
	[Export] public int mediumThreshold = 2000;
	[Export] public int largeThreshold = 8000;
	[Export] public CollisionShape2D bodyShape;
	[Export] public CollisionShape2D hurtShape;
	[Export] public float mediumHitbox = 1.4f;
	[Export] public float largeHitbox = 1.9f;
	private float absorbed;
	private float baseSpeed;
	private int stage; //0 is small, 1 is medium, 2 is large
	private int newStage;
	private PaintColor lastColor = PaintColor.None;
	private float hitboxScale;

	public override void _Ready()
	{
		base._Ready();
		baseSpeed = speed;
		SetStage(0);
	}

	private void Soak(float radius)
	{
		PaintColor sampled = PaintManager.Instance.GetCellColor(GlobalPosition);
		if(sampled != PaintColor.None)
		{
			lastColor = sampled;
		}

		int cells =  CountPainted(GlobalPosition, radius);
		if (cells <= 0)
		{
			return;
		}

		PaintManager.Instance.Erase(GlobalPosition, radius);

		absorbed += cells;
		if (absorbed >= largeThreshold)
		{
			newStage = 2;
		} else if (absorbed >= mediumThreshold)
		{
			newStage = 1;
		}

		if (newStage != stage)
		{
			SetStage(newStage);
		}
	}

	private int CountPainted(Vector2 worldPos, float cellRadius)
	{
		float cellRadiusSq = cellRadius * cellRadius;
		int count = 0;

		for(float y = -cellRadius; y <= cellRadius; y++)
		{
			for(float x = -cellRadius; x <= cellRadius; x++)
			{
				if(x * x + y * y > cellRadiusSq)
				{
					continue;
				}

				if(PaintManager.Instance.IsCellPainted(worldPos + new Vector2(x, y)))
				{
					count++;
				}
			}
		}
		return count;
	}

	protected override void Think()
	{
		Soak(soakRadius);
		ChasePlayer(speed);
	}

	protected override void OnAttackStart()
	{
		Soak(slamSoakRadius);
		base.OnAttackStart();
	}

	private void SetStage(int newStage)
	{
		stage = newStage;

		UpdateSprite();

		speed = baseSpeed * Mathf.Lerp(1f, maxSpeedMultiplier, stage / 2f);

		if(stage == 0)
		{
			hitboxScale = 1f;
		} else if(stage == 1)
		{
			hitboxScale = 1.5f;
		} else if(stage == 2)
		{
			hitboxScale = 2f;
			slamSoakRadius = 50f;
		}
		bodyShape.Scale = Vector2.One * hitboxScale;
		hurtShape.Scale = Vector2.One * hitboxScale;
	}

	protected override void OnDeathEffect()
	{
		if (absorbed <= 0 || lastColor == PaintColor.None)
		{
			return;
		}

		float radius = Mathf.Sqrt(absorbed / Mathf.Pi) * PaintManager.Instance.cellSize;
		PaintManager.Instance.Paint(GlobalPosition, radius, lastColor);
	}

	private void UpdateSprite()
	{
		smallSprite.Visible = stage == 0;
		mediumSprite.Visible = stage == 1;
		largeSprite.Visible = stage == 2;

		if(stage == 0)
		{
			sprite = smallSprite;
		} else if(stage == 1)
		{
			sprite = mediumSprite;
		} else if(stage == 2)
		{
			sprite = largeSprite;
		}

		sprite.FrameChanged += OnFrameChanged;
		sprite.AnimationFinished += OnAnimationFinished;

		sprite.Play("WALK");
	}
}
