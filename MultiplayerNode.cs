using Godot;
using System;

public partial class MultiplayerNode : Node3D
{
	[Export] Node3D characterNode;
	public void UpdatePosition(Vector3 newPosition)
	{
		characterNode.Position = newPosition;
	}
	
}
