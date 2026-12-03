using Godot;
using System;
using System.Threading.Tasks;

public partial class GameManager : Node
{
	public static GameManager Instance { get; private set; }
	public enum GameState
	{
		MainMenu,
		Transitioning,
		Playing,
		GateOpen,
		BossFight,
		Won,
		Lost
	}
	public GameState currentState { get;  set; } = GameState.MainMenu ;

	// Difficulty
	public enum Difficulty
	{
		Easy,
		Normal,
		Hard
	}
	public Difficulty difficulty = Difficulty.Normal;

	// True only when the player should move, swing and switch colors
	public bool bCanControlPlayer => currentState is GameState.Playing or GameState.GateOpen or GameState.BossFight;

	// Export variables
	[Export] public float coverageToWin { get; set; } = 0.8f;
	[Export] public float victoryRevealTime { get; set; } = 1.5f;
	[Export] public float cheerTime { get; set; } = 0.8f;
	[Export] public float levelHoldTime { get; set; } = 1.0f;
	[Export] public float endScreenDelay { get; set; } = 1.5f;
	// Level info
	[Export] public PackedScene mainMenuScreen;
	[Export] public PackedScene mainGameScene;
	[Export] public PackedScene [] levelScenes; // not including boss level
	[Export] public PackedScene bossLevelScene;
	[Export] public PackedScene gameOverScene;
	[Export] public PackedScene victoryScene;
	public bool bIsBossZone = false;

	public int kills {get; set;}
	public int zoneIndex {get; set;}
	public double runTime {get; set;} = 0; // in seconds
	public int zonesCleared {get; set;} // number of zones cleared, including the current one
	public int enemiesAlive {get; set;} // unsure if we will have ui for enemies alive, but if we do this is the counter

	private bool bIsTransitioning = false;
	private float revealAmount = 0f; // 0 = world is gray, 1 = world is full color
	private bool bRevealing = false; 
	private bool bIsHitStopping = false;


	public override void _Ready()
	{
		Instance = this;
		EventManager.Instance.CoverageChanged += OnCoverageChanged;
		EventManager.Instance.TransitionLevels += OnTransitionLevels;
		EventManager.Instance.PlayerDied += OnPlayerDied;
		SetWorldReveal(0f);
	}

	public override void _Process(double delta)
	{
		if (bCanControlPlayer)
		{
			runTime += delta;
		}

		if (bRevealing && revealAmount < 1f)
		{
			revealAmount += (float)delta / victoryRevealTime;
			if (revealAmount > 1f)
			{
				revealAmount = 1f;
			}
			SetWorldReveal(revealAmount);
		}
 	}

	public void StartNewGame()
	{
		GetTree().Paused = false;
		GetTree().ChangeSceneToPacked(mainGameScene);
	}

	public void GoToMainMenu()
	{
		GetTree().Paused = false;
		currentState = GameState.MainMenu;
		bRevealing = false;
		revealAmount = 0f;
		Engine.TimeScale = 1.0;
		SetWorldReveal(0f);
		GetTree().ChangeSceneToPacked(mainMenuScreen);
	}

	public void MainGameReady()
	{
		StartRun();
		GoToLevel(levelScenes[zoneIndex], GameState.Playing);
	}

	public void StartRun()
	{
		kills = 0;
		zoneIndex = 0;
		enemiesAlive = 0;
		runTime = 0;
		zonesCleared = 0;
		bIsBossZone = false;
		bIsTransitioning = false;
		GetTree().Paused = false;
		bRevealing = false;
		revealAmount = 0f;
		Engine.TimeScale = 1.0;
		SetWorldReveal(0f);
	}

	public async void GoToLevel(PackedScene newLevel, GameState newState)
	{
		if (bIsTransitioning)
		{
		  return;
		}
		bIsTransitioning = true;

		currentState = GameState.Transitioning;
		enemiesAlive = 0;

		LevelTransition transition = MainGame.Instance.transitionRoot;

		await transition.FadeToBlack();

		bRevealing = false;
		revealAmount = 0f;
		SetWorldReveal(0f);

		MainGame.Instance.LoadLevel(newLevel);

		await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame);
		await ToSignal(GetTree().CreateTimer(transition.holdDuration), SceneTreeTimer.SignalName.Timeout);

		EventManager.Instance.EmitSignal(EventManager.SignalName.ZoneStarted, zoneIndex);

		await transition.FadeFromBlack();

		currentState = newState;
		bIsTransitioning = false;
	}

	public async void OnTransitionLevels()
	{
		if (bIsTransitioning)
		{
		   return;
		}
		if (currentState == GameState.BossFight || currentState == GameState.Won || currentState == GameState.Lost)
		{
			return;
		}

		bIsTransitioning = true;
		currentState = GameState.Transitioning;
		zonesCleared++;

		await CelebrateZone();
		await Wait(levelHoldTime);

		bIsTransitioning = false;
		zoneIndex++;
		if (zoneIndex >= levelScenes.Length)
		{
			bIsBossZone = true;
			GoToLevel(bossLevelScene, GameState.BossFight);
		}
		else
		{
			GoToLevel(levelScenes[zoneIndex], GameState.Playing);
		}
			
	}

	public bool IsBossZone()
	{
		return bIsBossZone;
	}

	public void OnCoverageChanged(float coverage)
	{
		if (coverage < coverageToWin)
		{
			return;
		}

		if (currentState == GameState.Playing)
		{
			currentState = GameState.GateOpen;
			EventManager.Instance.EmitSignal(EventManager.SignalName.GateOpened);
		}
		else if (currentState == GameState.BossFight)
		{
			WinGame();
		}
	}

	private async Task CelebrateZone()
	{
		foreach (Node node in GetTree().GetNodesInGroup("enemies"))
		{
			Enemy enemy = node as Enemy;
			if (enemy != null)
			{
				enemy.Kill();
			}
		}

		EventManager.Instance.EmitSignal(EventManager.SignalName.ZoneCleared);

		if (MainGame.Instance != null && MainGame.Instance.player != null)
		{
			MainGame.Instance.player.PlayVictory();
		}

		await Wait(cheerTime);

		revealAmount = 0f;
		bRevealing = true;
		await Wait(victoryRevealTime);
	}

	private async void WinGame()
	{
		currentState = GameState.Won;
		EventManager.Instance.EmitSignal(EventManager.SignalName.GameWon);

		await CelebrateZone();
		await Wait(endScreenDelay);

		if (currentState != GameState.Won)
		{
			return;
		}
		MainGame.Instance.ShowVictoryScreen();
	}

	public async void OnPlayerDied()
	{
		if (currentState == GameState.Won || currentState == GameState.Lost)
		{
			return;
		}
		currentState = GameState.Lost;

		await Wait(endScreenDelay);
		if (currentState != GameState.Lost)
		{
			return;
		}
		MainGame.Instance.ShowGameOverScreen();
	}

	private async Task Wait(float seconds)
	{
		await ToSignal(GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
	}

	private void SetWorldReveal(float value)
	{
		RenderingServer.GlobalShaderParameterSet("world_reveal", value);
	}

	public static string FormatTime(double seconds)
	{
		int totalSeconds = (int)seconds;
		int minutes = totalSeconds / 60;
		int secondsLeft = totalSeconds % 60;
		return minutes + ":" + secondsLeft.ToString("00");
	}

	public float GetSpawnTimeMultiplier()
	{
		if (difficulty == Difficulty.Easy)
		{
			return 1.5f;
		}
		if (difficulty == Difficulty.Hard)
		{
			return 0.6f;
		}
		return 1f;
	}

	public float GetMaxEnemiesMultiplier()
	{
		if (difficulty == Difficulty.Easy)
		{
			return 0.6f;
		}
		if (difficulty == Difficulty.Hard)
		{
			return 1.5f;
		}
		return 1f;
	}

	public int GetPlayerMaxHealth()
	{
		if (difficulty == Difficulty.Easy)
		{
			return 8;
		}
		return 6;
	}

	public float GetPaintSizeMultiplier()
	{
		if (difficulty == Difficulty.Easy)
		{
			return 1.25f;
		}
		return 1f;
	}

	public int GetBrushDamage()
	{
		if (difficulty == Difficulty.Easy)
		{
			return 2;
		}
		return 1;
	}

	public async void HitStop(float seconds)
	{
		if (bIsHitStopping)
		{
			return;
		}
		bIsHitStopping = true;
		Engine.TimeScale = 0.05;

		await ToSignal(GetTree().CreateTimer(seconds, true, false, true), SceneTreeTimer.SignalName.Timeout);

		Engine.TimeScale = 1.0;
		bIsHitStopping = false;
	}

}
