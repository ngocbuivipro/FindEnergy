using System.Collections.Generic;
using Fusion;
using Fusion.Sockets;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class NetworkLauncher : MonoBehaviour, INetworkRunnerCallbacks
{
    [SerializeField]
    private NetworkRunner _runner;

    [Header("Header")]
    [SerializeField]
    private SceneRef level0;
    [SerializeField]
    private SceneRef lobby;

    //Code xu ly Player
    [Header("Player Prefab")]
    [SerializeField]
    private NetworkPrefabRef _playerPrefab;
    private Dictionary<PlayerRef, NetworkObject> _spawnedCharacters = new Dictionary<PlayerRef, NetworkObject>();

    //Handle Annoucment
    [SerializeField]
    private TextMeshProUGUI serverMessText;
    

    public void Onclick_StartGame()
    {
        StartGame(GameMode.AutoHostOrClient);
    }

    async void StartGame(GameMode mode)
    {
        SetStatus("Loading...", Color.yellow);
        _runner.ProvideInput = true;
        _runner.AddCallbacks(this);
        var result = 
        await _runner.StartGame(new StartGameArgs()
        {
            GameMode = mode,
            SessionName = "MyGame",
            Scene = level0
        });
        if (!result.Ok)
        {
            SetStatus("Failed to join room: " + result.ShutdownReason, Color.red);
        } else
        {
            SetStatus("Joined room successfully!", Color.green);
        }
        DontDestroyOnLoad(gameObject);
    }

    //Code nay de sinh player
    private void SpawnPlayer(NetworkRunner runner, PlayerRef player)
    {
        if (_spawnedCharacters.ContainsKey(player)) return;
        // Lay vi tri spawn
        Transform sp = SpawnPointManager.Instance.GetSpawnPoint(player.RawEncoded);
        Vector3 spawnPos = sp.position;
        Quaternion spawnRot = sp.rotation;

        //Spawn Player
        NetworkObject playerObj = runner.Spawn(
            _playerPrefab, 
            spawnPos, 
            spawnRot, 
            player);

        //Save to Dictionary
        _spawnedCharacters.Add(player, playerObj);
    }

    public void OnSceneLoadStart(NetworkRunner runner)
    {
        if (runner.IsServer)
        {
            _spawnedCharacters.Clear();
        }
    }

    public void OnSceneLoadDone(NetworkRunner runner)
    {
        if (runner.IsServer && SceneManager.GetActiveScene().buildIndex != lobby.AsIndex)
        {
            foreach (var player in runner.ActivePlayers)
            {
                SpawnPlayer(runner, player);
            }
        }
    }


    public void OnInput(NetworkRunner runner, NetworkInput input)
    {
        PlayerInputData data = new PlayerInputData()
        {
            MoveX = Input.GetAxisRaw("Horizontal"),
            JumpPressed = Input.GetKey(KeyCode.Space)
        };
        input.Set(data);
    }

    
    public void OnPlayerJoined(NetworkRunner runner, PlayerRef player)
    {
        if (runner.IsServer && SceneManager.GetActiveScene().buildIndex != lobby.AsIndex)
        {
            SpawnPlayer(runner, player);
        }
    }

    public void OnPlayerLeft(NetworkRunner runner, PlayerRef player)
    {
        if (runner.IsServer)
        {
            if (_spawnedCharacters.TryGetValue(player, out NetworkObject obj))
            {
                runner.Despawn(obj);
                _spawnedCharacters.Remove(player);
            }
        }
        
    }

    public void OnConnectedToServer(NetworkRunner runner)
    {
     
    }

    public void OnShutdown(NetworkRunner runner, ShutdownReason shutdownReason)
    {
        if (shutdownReason != ShutdownReason.Ok)
        {
            SetStatus("Room is full or connection failed", Color.red);
        }
    }

    //callback khac
    public void OnInputMissing(NetworkRunner runner, PlayerRef player, NetworkInput input) { }
    public void OnDisconnectedFromServer(NetworkRunner runner, NetDisconnectReason reason) { }
    public void OnConnectRequest(NetworkRunner runner, NetworkRunnerCallbackArgs.ConnectRequest request, byte[] token) { }
    public void OnConnectFailed(NetworkRunner runner, NetAddress remoteAddress, NetConnectFailedReason reason) { }
    public void OnUserSimulationMessage(NetworkRunner runner, SimulationMessagePtr message) { }
    public void OnSessionListUpdated(NetworkRunner runner, List<SessionInfo> sessionList) { }
    public void OnCustomAuthenticationResponse(NetworkRunner runner, Dictionary<string, object> data) { }
    public void OnHostMigration(NetworkRunner runner,HostMigrationToken hostMigrationToken) { }
    public void OnObjectExitAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }
    public void OnObjectEnterAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }
    public void OnReliableDataReceived(NetworkRunner runner, PlayerRef player, ReliableKey key, System.ArraySegment<byte> data) { }
    public void OnReliableDataProgress(NetworkRunner runner, PlayerRef player, ReliableKey key, float progress) { }

    //SET MESS TEXT
    private void SetStatus(string message, Color color)
    {
        serverMessText.text = message;
        serverMessText.color = color;
    }
}
