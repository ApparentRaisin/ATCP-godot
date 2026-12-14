using Godot;
using Godot.Collections;

public partial class CharacterVisualsController : Node3D
{
	[Export] Node3D body;
	[Export] Node3D playerRefrence;

	[Export] Array<Node3D> toReplicate;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		body.GlobalRotationDegrees = playerRefrence.GlobalRotationDegrees + new Vector3(0,180,0);
		body.GlobalPosition = playerRefrence.GlobalPosition + Vector3.Down * 0.7f;
		
		for(int i =0; i < toReplicate.Count; i++)
		{
			toReplicate[i].GlobalRotationDegrees = playerRefrence.GlobalRotationDegrees + new Vector3(0,180,0);
		}
	}
}
