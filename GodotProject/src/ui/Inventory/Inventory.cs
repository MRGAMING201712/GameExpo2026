using Godot;
using System;

public partial class Inventory : Control
{
	[Export] public CheckBox redBox;
	[Export] public CheckBox blueBox;
	[Export] public CheckBox yellowBox;
	[Export] public Button closeButton;

	private CheckBox[] boxes;

	public override void _Ready()
	{
		ProcessMode = ProcessModeEnum.Always;

		boxes = new CheckBox[] { redBox, blueBox, yellowBox };
		for (int i = 0; i < boxes.Length; i++)
		{
			int index = i;
			boxes[i].Toggled += (bool on) => OnToggled(index, on);
		}

		closeButton.Pressed += Close;
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (@event.IsActionPressed("inventory"))
		{
			if (Visible)
			{
				Close();
			}
			else if (Openable())
			{
				Open();
			}
			else
			{
				return;
			}
			GetViewport().SetInputAsHandled();
		}
		else if (Visible && @event.IsActionPressed("pause"))
		{
			Close();
			GetViewport().SetInputAsHandled();
		}
	}

	private bool Openable()
	{
		return GameManager.Instance != null
		&& GameManager.Instance.bCanControlPlayer
		&& !GetTree().Paused
		&& MainGame.Instance?.player != null;
	}

	private void Open()
	{
		Refresh();
		Visible = true;
		GetTree().Paused = true;
		closeButton.GrabFocus();
	}

	private void Close()
	{
		Visible = false;
		GetTree().Paused = false;
	}

	private void Refresh()
	{
		Player player = MainGame.Instance.player;

		for (int i = 0;i < boxes.Length; i++)
		{
			bool unlocked = i <= player.GetMaxColor();
			boxes[i].Disabled = !unlocked;
			boxes[i].SetPressedNoSignal(unlocked && player.colorEnabled[i]);
			boxes[i].Text = !unlocked ? "LOCKED" : player.colorEnabled[i] ? "ENABLED" : "DISABLED";
		}
	}

	private void OnToggled(int index, bool on)
	{
		Player player = MainGame.Instance.player;

		if(!player.SetColorEnabled(index, on))
		{
			boxes[index].SetPressedNoSignal(true);
			return;
		}
		boxes[index].Text = on ? "ENABLED" : "DISABLED";
	}
}
