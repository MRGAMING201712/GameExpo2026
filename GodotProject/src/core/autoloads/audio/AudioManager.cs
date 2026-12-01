using Godot;
using System;
using System.Collections.Generic;

public partial class AudioManager : Node
{
	public static AudioManager Instance { get; private set; }

	[Export] public AudioStream buttonClick;
	[Export] public AudioStream enemyDeath;
	[Export] public AudioStream gateOpen;
	[Export] public AudioStream hit;
	[Export] public AudioStream woosh1;
	[Export] public AudioStream woosh2;
	[Export] public AudioStream music;
	[Export] public int maxAudio = 8;

	private readonly Dictionary<string, AudioStream> sounds = new();
	private readonly List<AudioStreamPlayer> pool = new();
	private AudioStreamPlayer musicPlayer;
	private int lastPlayerHealth = -1;

	public override void _Ready()
	{
		Instance = this;
		ProcessMode = ProcessModeEnum.Always;

		sounds["buttonClick"] = buttonClick;
		sounds["enemyDeath"] = enemyDeath;
		sounds["gateOpen"] = gateOpen;
		sounds["hit"] = hit;
		sounds["woosh1"] = woosh1;
		sounds["woosh2"] = woosh2;

		for(int i = 0; i < maxAudio;i++)
		{
			AudioStreamPlayer p = new AudioStreamPlayer();
			AddChild(p);
			pool.Add(p);
		}

		EventManager.Instance.GateOpened += OnGateOpened;
		EventManager.Instance.PlayerHealthChanged += OnPlayerHealthChanged;
		EventManager.Instance.PlaySfx += OnPlaySfx;		

		if (music != null)
		{
			musicPlayer = new AudioStreamPlayer();
			musicPlayer.Stream = music;
			musicPlayer.VolumeDb = -5f;
			AddChild(musicPlayer);
			musicPlayer.Play();
		}
	}

	public void Play(string name)
	{
		if (!sounds.TryGetValue(name, out AudioStream stream) || stream == null)
		{
			return;
		}

		AudioStreamPlayer free = null;
		foreach ( AudioStreamPlayer p in pool)
		{
			if (!p.Playing)
			{
				free = p;
				break;
			}
		}
		if (free == null)
		{
			free = pool[0];
		}

		free.Stream = stream;
		free.Play();
	}

	private void OnPlaySfx(string name)
	{
		Play(name);
	}

	private void OnGateOpened()
	{
		Play("gateOpen");
	}

	private void OnPlayerHealthChanged(int current, int max)
	{
		if(lastPlayerHealth >= 0 && current < lastPlayerHealth)
		{
			Play("hit");
		}
		lastPlayerHealth = current;
	}

	private void OnButtonPressed()
	{
		Play("buttonClick");
	}

	private void OnNodeAdded(Node node)
	{
		if (node is BaseButton button)
		{
			button.Pressed +=OnButtonPressed;
		}
	}
}
