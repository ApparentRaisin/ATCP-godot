using Godot;
using System;
using System.Collections.Generic;

public partial class NetworkManager : Node
{
	public static NetworkManager instance;

	PackedScene multiplayerNode;
	public override void _Ready()
	{
		instance = this;
		Multiplayer.PeerConnected += OnPeerConnected;
		multiplayerNode = GD.Load<PackedScene>("res://MultiplayerController.tscn");
	}

	public Dictionary<int, MultiplayerNode> players = new Dictionary<int, MultiplayerNode>();

	public static bool isConnected = true;
	
	public int imageRefrence = 0;
	int currentConnectedImageRefID = 0;
	void OnPeerConnected(long id)
	{
		GD.Print("connected id: " + id);
		connectedReadyDictionary.Add(id,true);
		if(Multiplayer.IsServer() == true)
		{
			for(int i = 0; i < PaintingController.instance.pngImages.Count; i++)
			{
				RpcId(id, MethodName.SendImage_authority, [PaintingController.instance.pngImages[i], i]);
			}

			RpcId(id, MethodName.FinishingSendImages_authority, null);

			Node newMultiplayer = multiplayerNode.Instantiate();
			currentConnectedImageRefID++;
			((MultiplayerNode)newMultiplayer).thisPlayerID = (int)id;
			((MultiplayerNode)newMultiplayer).paintID = currentConnectedImageRefID;
			GetTree().CurrentScene.AddChild(newMultiplayer, true);
			//players.Add((int)id, newMultiplayer as MultiplayerNode);
		}
		
		if(id == 1)
		{
			isConnected = true;
		}

	}

	public void AddPlayerNode(MultiplayerNode node, int id)
	{
		players.Add((int)id, node);
	}

	public void SendDrawingImage(Image tex, int refrence)
	{
		if(Multiplayer.IsServer() == true)
		{
			foreach(long key in connectedReadyDictionary.Keys)
			{
				if (connectedReadyDictionary[key])
				{
					RpcId(key, MethodName.SendImage_authority, [tex.SavePngToBuffer(), refrence]);
					connectedReadyDictionary[key] = false;
				}
			}
		}
		else if(serverReady == true)
		{
			RpcId(0, MethodName.SendImage_client, [tex.SavePngToBuffer(), refrence]);
		}        
	}

	[Signal] public delegate void OnFinishRecieveImagesEventHandler();

	[Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
	void FinishingSendImages_authority()
	{
		EmitSignal("OnFinishRecieveImages", null);
	}
	[Signal] public delegate void OnRecieveImageEventHandler(byte[] bytes, int currentImage);

	[Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
	void SendImage_authority(byte[] imageBuffer, int currentImage)
	{
		EmitSignal("OnRecieveImage", [imageBuffer, currentImage]);
		RpcId(0, MethodName.ConfirmRecieveImage_client, null);
	}

	Dictionary<long, bool> connectedReadyDictionary = new Dictionary<long, bool>();

	[Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
	void ConfirmRecieveImage_client()
	{
		connectedReadyDictionary[Multiplayer.GetRemoteSenderId()] = true;
	}

	[Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
	void SendImage_client(byte[] imageBuffer, int currentImage)
	{
		EmitSignal("OnRecieveImage", [imageBuffer, currentImage]);
	}

	bool serverReady = true;

	[Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
	void ConfirmRecieveImage_authority()
	{
		serverReady = true;
	}

	[Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
	void StartRecieveImage_authority()
	{
		serverReady = false;
	}

	[Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
	void StartRecieveImage_client()
	{
		serverReady = false;
		Rpc(MethodName.StartRecieveImage_authority, null);
	}

	[Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
	void UpdatePlayerPosition_client(int player, Vector3 newPosition, Vector3 newRotation)
	{
		if (Multiplayer.IsServer())
		{
			players[player].UpdatePosition(newPosition, newRotation);
		}		
	}

	public void UpdatePosition(Vector3 newPosition, Vector3 newRotation)
	{
		if (Multiplayer.IsServer())
		{
			players[Multiplayer.GetUniqueId()].UpdatePosition(newPosition, newRotation);
		}
		else
		{
			RpcId(0,MethodName.UpdatePlayerPosition_client, [Multiplayer.GetUniqueId(), newPosition, newRotation]);
		}
		
	}

	[Signal] public delegate void OnServerStartEventHandler();
	public string StartServer()
	{
		var server = GDExtensionBindgen.IrohServer.Start();
		Multiplayer.MultiplayerPeer = server;
		Node newMultiplayer = multiplayerNode.Instantiate();
		((MultiplayerNode)newMultiplayer).thisPlayerID = Multiplayer.GetUniqueId();
		((MultiplayerNode)newMultiplayer).paintID = currentConnectedImageRefID;
		GetTree().CurrentScene.AddChild(newMultiplayer);
		//players.Add(Multiplayer.GetUniqueId(), newMultiplayer as MultiplayerNode);
		EmitSignal("OnServerStart", null);
		return server.ConnectionString();
	}

	public void ConnectToServer(string connectionString)
	{
		isConnected = false;
		GDExtensionBindgen.IrohClient client = GDExtensionBindgen.IrohClient.NetworkConnect(connectionString);
		Multiplayer.MultiplayerPeer = client;
		Multiplayer.ConnectionFailed += () => GD.Print("Connection Error: ", client.ConnectionError());
	}

}
