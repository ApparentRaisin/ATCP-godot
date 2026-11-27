using Godot;
using System;
using System.Collections.Generic;

public partial class NetworkManager : Node
{
    public static NetworkManager instance;
    public override void _Ready()
    {
        instance = this;
        Multiplayer.PeerConnected += OnPeerConnected;
    }

    void OnPeerConnected(long id)
    {
        GD.Print(id);
        connectedReadyDictionary.Add(id,true);
        if(Multiplayer.IsServer() == true)
        {
            for(int i = 0; i < PaintingController.instance.pngImages.Count; i++)
            {
                RpcId(id, MethodName.SendImage_authority, [PaintingController.instance.pngImages[i], i]);
            }

            RpcId(id, MethodName.FinishingSendImages_authority, null);          
        }        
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


    public string StartServer()
    {
        var server = GDExtensionBindgen.IrohServer.Start();
        Multiplayer.MultiplayerPeer = server;
        return server.ConnectionString();
    }

    public void ConnectToServer(string connectionString)
    {
        GDExtensionBindgen.IrohClient client = GDExtensionBindgen.IrohClient.NetworkConnect(connectionString);
        Multiplayer.MultiplayerPeer = client;
        Multiplayer.ConnectionFailed += () => GD.Print("Connection Error: ", client.ConnectionError());
    }

}
