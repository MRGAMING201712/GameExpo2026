using Godot;
using System;

public partial class EventManager : Node
{
	public static EventManager Instance { get; private set; }

	// Paint Signals
	[Signal] public delegate void CoverageChangedEventHandler(float coverage);

	// Player Signals
	[Signal] public delegate void PlayerHealthChangedEventHandler(int current, int max);
	[Signal] public delegate void PlayerDiedEventHandler();
	[Signal] public delegate void PaintColorChangedEventHandler(int colorIndex, int availableColors); // availableColors = highest unlocked index


	// Gate Signal
	[Signal] public delegate void GateOpenedEventHandler();

	// Level Signals
	[Signal] public delegate void ZoneStartedEventHandler(int zoneIndex); // ui might need to read this
	[Signal] public delegate void TransitionLevelsEventHandler();
	[Signal] public delegate void GameWonEventHandler();
	[Signal] public delegate void ZoneClearedEventHandler(); // when the player enters the gate

	//Audio Signal
	[Signal] public delegate void PlaySfxEventHandler(string name);










	public override void _Ready()
	{
		Instance = this;
	}
}
