using Godot;
using System;

public partial class OpenSceneButton : Button
{
    [Export] PackedScene sceneToOpen;
    public override void _Ready()
    {
        this.Pressed += OnPressed; 
    }

    public void OnPressed()
    {
        if(sceneToOpen == null)
        {
            return;
        }
        GetTree().ChangeSceneToPacked(sceneToOpen);
    }
}
