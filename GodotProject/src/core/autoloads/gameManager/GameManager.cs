using Godot;
using System;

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

	// True only when the player should move, swing and switch colors
	public bool bCanControlPlayer => currentState is GameState.Playing or GameState.GateOpen or GameState.BossFight;

	// Export variables
	[Export] public float coverageToWin { get; set; } = 0.8f;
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
	public double runTime {get; set;} = 0; // time taken to complete the run, in seconds
	public int zonesCleared {get; set;} // number of zones cleared, including the current one
	public int enemiesAlive {get; set;} // unsure if we will have ui for enemies alive, but if we do this is the counter

	private bool bIsTransitioning = false;


	public override void _Ready()
	{
		Instance = this;
		EventManager.Instance.CoverageChanged += OnCoverageChanged;
		EventManager.Instance.TransitionLevels += OnTransitionLevels;
		EventManager.Instance.PlayerDied += OnPlayerDied;
	}

	public override void _Process(double delta)
	{
		if (bCanControlPlayer)
		{
			runTime += delta;
		}
	}

	public void StartNewGame()
	{
		GetTree().ChangeSceneToPacked(mainGameScene);
	}

	public void GoToMainMenu()
	{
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

		MainGame.Instance.LoadLevel(newLevel);

		await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame);
		await ToSignal(GetTree().CreateTimer(transition.holdDuration), SceneTreeTimer.SignalName.Timeout);

		EventManager.Instance.EmitSignal(EventManager.SignalName.ZoneStarted, zoneIndex);

		await transition.FadeFromBlack();

		currentState = newState;
		bIsTransitioning = false;
	}

	public void OnTransitionLevels()
	{
		if (bIsTransitioning)
		{
		   return; 
		} 

		zoneIndex++;
		if(zoneIndex != 0)
		{
			zonesCleared++;
		}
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

	public void OnCoverageChanged(float coverage)
	{
		GD.Print(coverage);
		if (currentState == GameState.Playing && coverage >= coverageToWin)
		{
			currentState = GameState.GateOpen;
			EventManager.Instance.EmitSignal("GateOpened");
		}
	}

	public static string FormatTime(double seconds)
	{
		int totalSeconds = (int)seconds;
		int minutes = totalSeconds / 60;
		int secondsLeft = totalSeconds % 60;
		return minutes + ":" + secondsLeft.ToString("00");
	}

	public void OnPlayerDied()
	{
		currentState = GameState.Lost;
		GetTree().Paused = true;
		MainGame.Instance.ShowGameOverScreen();
	}
}
