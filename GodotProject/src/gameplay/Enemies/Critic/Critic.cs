using Godot;
using System;
using System.Collections.Generic;

public partial class Critic : Enemy
{
	[Export] public float wipeInterval= 15f;
	[Export] public float telegraphTime = 1.4f;
	[Export] public float stampRange = 150f;
	[Export] public float enrageSpeedScale = 1.5f;
	[Export] public float enrageWipeScale = .7f;
	[Export] public float stampOffset = 50f;
	private double wipeTimer;
	private double telegraphTimer;
	private bool wiping;  
	private bool enraged;
	private bool victoryStarted;

	public override void _Ready()
	{
		base._Ready();
		wipeTimer = wipeInterval;
		canBeKnockedBack = false;
		sprite.FrameChanged += OnCriticFrameChanged;
		healthComponent.HealthChanged += OnBossHealthChanged;
	}

	protected override void Tick(double delta)
	{
		base.Tick(delta);
		if(wiping)
		{
			attackRange = stampRange;
		}

		if(!wiping)
		{
			wipeTimer -= delta;
			if(wipeTimer <= 0.0)
			{
				wiping = true;
				telegraphTimer = telegraphTime;
			}
		}
		else
		{
			float t = (float)(Time.GetTicksMsec() / 1000.0);
			float pulse = 0.5f + 0.5f * Mathf.Sin(t * 12f);
			sprite.Modulate = Colors.White.Lerp(new Color(1f, 0.25f, 0.25f), pulse);

			telegraphTimer -= delta;
			if (telegraphTimer <= 0)
			{
				WipeAllPaint();
				wiping = false;
				wipeTimer = wipeInterval;
				sprite.Modulate = Colors.White;
				PlayAnim("WALK");
			}
		}
	}

	protected override void Think()
	{

		if(wiping)
		{
			Velocity = Vector2.Zero;
			bool hurting = sprite.Animation.ToString() == "HURT" && sprite.IsPlaying();
			if(!hurting)
			{
				PlayAnim("SWEEP");
			}
			return;
		}
		ChasePlayer(speed);
	}

	private void OnCriticFrameChanged()
	{
		if (state != EnemyState.Attack || sprite.Animation.ToString() != "ATTACK")
		{
			return;
		}
		
		Vector2 stampPos = GlobalPosition + new Vector2(facingLeft ? -stampOffset : stampOffset, 0f);
		
		PaintManager.Instance.Erase(stampPos, 20f);

		if(player.GlobalPosition.DistanceTo(stampPos) <= 20f)
		{
			player.TakeDamage(attackDamage);
		}
	}

	private void WipeAllPaint()
	{
		PaintManager.Instance.Erase(GlobalPosition, 2000f);
	}

	private void OnBossHealthChanged(int current, int max)
	{
		if(enraged || current <= 0 || current > max / 2)
		{
			return;
		}

		enraged = true;
		wipeInterval *= enrageWipeScale;
		wipeTimer = Math.Min(wipeTimer, wipeInterval);
		speed *= enrageSpeedScale;
	}

	protected override void Die()
	{
		if (state == EnemyState.Dead)
		{
			return;
		}

		base.Die();
		OnDeathEffect();
	}

	protected override void OnDeathEffect()
	{
		base.OnDeathEffect();
		if (victoryStarted)
		{
			return;
		}
		victoryStarted = true;
		RunVictory();
	}

	private async void RunVictory()
	{
		MainGame main = MainGame.Instance;
		GameManager gm = GameManager.Instance;
		SceneTree tree = GetTree();
		gm.currentState = GameManager.GameState.Won;
		gm.zonesCleared++;

		EventManager.Instance.EmitSignal(EventManager.SignalName.GameWon);
		main.player.PlayVictory();
		List<Enemy> enemies = new List<Enemy>();
		foreach (Node root in new Node[] { main.levelRoot, main.entityRoot })
		{
			Collect(root, enemies);
		}

		foreach (Enemy enemy in enemies)
		{
			if (enemy != this)
			{
				enemy.TakeDamage(9999);
			}
		}

		Tween reveal = tree.CreateTween();
		reveal.TweenMethod(Callable.From<float>(SetWorldReveal), 0f, 1f, 2f);

		await tree.ToSignal(tree.CreateTimer(5f), SceneTreeTimer.SignalName.Timeout);

		if (IsInstanceValid(main))
		{
			main.ShowVictoryScreen();
		}
	}

	private static void SetWorldReveal(float amount)
	{
		RenderingServer.GlobalShaderParameterSet("world_reveal", amount);
	}

	private static void Collect<T>(Node root, List<T> found) where T: Node
	{
		foreach (Node child in root.GetChildren())
		{
			if (child is T match)
			{
				found.Add(match);
			}
			Collect(child, found);
		}
	}
}
