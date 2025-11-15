using System;
using BestHTTP.SocketIO3;
using BestHTTP.SocketIO3.Events;
using UnityEngine;

public class NetworkManager : MonoBehaviour
{

    public static SocketManager manager;
        public static Socket socket;

        public void EstablishConnection(Action success = null)
        {


            //Utils.Log("starting COnnectionWithServer" + GlobalParam.serverUrl);
            var options = new SocketOptions();
            options.AutoConnect = false; // Disable auto-connect
            manager = new SocketManager(new Uri("http://localhost:3000/"), options);
            socket = manager.GetSocket();
            EventSubscirber();
            manager.Open();
        }

        private void EventSubscirber()
        {
            socket.On<ConnectResponse>(SocketIOEventTypes.Connect, OnConnectedServer);
            //socket.On<ConnectResponse>(SocketIOEventTypes.Error, OnError);
            socket.On(SocketIOEventTypes.Disconnect, OnDisconnect);
            socket.On<string>("diceRolled", diceRolled);
        }

    private void diceRolled(string data)
    {
        Debug.Log("Dice rolled data from server: " + data);
        
    }

    private void OnDisconnect()
    {
        manager.Close();
        Debug.Log("Disconnected from server");
        
    }

    private void OnConnectedServer(ConnectResponse response)
    {
        socket.Emit("rollDice", "");
        Debug.Log("Connected to server: " + response.ToString());
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        EstablishConnection();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    
}
