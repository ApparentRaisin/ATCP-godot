using Godot;
using System;
using System.ComponentModel;

public partial class SpawnController : MultiplayerSpawner
{
	[Export] PackedScene multi;
	[Export] RemoteTransform3D player;

	[Export] MultiplayerSynchronizer sync;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Multiplayer.PeerConnected += OnPeerConnected;
		NetworkManager.instance.OnServerStart += OnServerStart;
	}

	void OnServerStart()
	{
		//var m = multi.Instantiate();
		//m.Name = "MultiPLayer_1";
		//GetTree().CurrentScene.AddChild(m);
		
	}

	void OnPeerConnected(long id)
	{
		if (Multiplayer.IsServer())
		{
			//var m = multi.Instantiate();
			//m.Name = "MultiPlayer_" + id.ToString();
			//GetTree().CurrentScene.AddChild(m);
			//m.SetMultiplayerAuthority((int)id);
			//((Node3D)m).Position += new Vector3(id,0,0);
		}
		else if(id == 1)
		{
			//var m = multi.Instantiate();
			//m.Name = "MultiPLayer_1";
			//GetTree().CurrentScene.AddChild(m);

			var m = multi.Instantiate();
			m.Name = "MultiPlayer_" + id.ToString();
			GetTree().CurrentScene.AddChild(m);
			m.SetMultiplayerAuthority((int)id);
			player.RemotePath = ((Node3D)m).GetPath();
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
